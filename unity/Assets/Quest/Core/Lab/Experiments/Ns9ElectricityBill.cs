using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, cost of electrical power. Every one of the nine Term 3 and 4 papers has the same sum: power × time × price, for 3 marks,
    /// and the papers of 2025 and 2026 also turn it round and ask how many hours a voucher lasts (see
    /// docs/natural-sciences-grade-9-plan.md). The learner takes the sum step by step beside a prepaid meter. The wrong choices are the
    /// known slips: watts not changed to kilowatts, one day in place of all the days, multiplying where the sum must divide.
    /// </summary>
    public class Ns9ElectricityBill : Experiment, IGrade9
    {
        public class Thing { public string Name, Short; public int Watts; }
        public static readonly Thing[] Things =
        {
            new Thing { Name = "a kettle", Short = "Kettle", Watts = 2000 }, new Thing { Name = "a heater", Short = "Heater", Watts = 1500 }, new Thing { Name = "a television", Short = "Television", Watts = 100 },
            new Thing { Name = "a fridge", Short = "Fridge", Watts = 250 }, new Thing { Name = "an LED bulb", Short = "LED bulb", Watts = 10 }, new Thing { Name = "an old bulb", Short = "Old bulb", Watts = 60 }
        };
        public static readonly string[] Kinds = { "The cost", "How long a voucher lasts", "Which bulb saves money" };

        /// <summary>One problem: its words, its steps, and what the meter must show at the end.</summary>
        public class Problem { public int Kind; public Thing What; public double Hours, Days, Price, Voucher, Energy, Answer; public string Text = ""; public List<Ns9Move> Steps = new List<Ns9Move>(); }

        Problem now; Ns9Steps steps; LabChoice kind; int solved; double run = -1;
        AtpForcesBoard board; Sign text; readonly Sign[] log = new Sign[4]; Prop kettle, heater; Bulb9 lamp; Shape tv, screen, fridge, fridgeLines, box, glass; Sign units, money, unitsName, moneyName, name;
        class Bulb9 { public Prop Prop; public Shape Halo; }

        public override string Id => "ns9-electricity-bill";
        public override string Title => "The electricity bill, step by step";
        public override string Topic => "Cost of electrical power";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Work out what an appliance costs to use, how long a prepaid voucher lasts, and how much a better bulb saves.";
        public override string[] Method => new[]
        {
            "Read the problem on the board.",
            "Take one step at a time. Choose the right line of working, then check it.",
            "When the sum is done, the prepaid meter runs and shows that you are right.",
            "Do all three kinds of problem. The exam asks each of them."
        };
        public override string Model => "Each appliance uses its full power all the time. A real fridge and a real heater switch themselves off and on. The prices are examples: look at a voucher in your home for the real price.";
        public override string[] DataSheet => new[] { "Energy (kWh) = power (kW) × time (h)", "Cost = power (kW) × time (h) × price of one unit", "1 kW = 1 000 W", "1 unit = 1 kWh" };

        public Problem Now => now; public Ns9Steps Steps => steps; public int Solved => solved;
        public static string Rand(double v) { string s = Num(Math.Round(v, 2), 2); int c = s.IndexOf(','); return "R" + (c < 0 ? s + ",00" : s.PadRight(c + 3, '0')); }

        protected override void Build()
        {
            board = new AtpForcesBoard(Scene, new V3(0, 4.05, 2.9), 8.6, 3.5, 0.06);
            text = board.Words("", 0, 0.95, 0.3, "1E3A8A"); for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, -0.12 - 0.42 * i, 0.27);
            kettle = Scene.Add("ElectrodynamicsKettle", -1.9, 0, 0.3); kettle.Scale = 0.7; heater = Scene.Add("ElectrodynamicsHeater", -1.9, 0, 0.3); heater.Scale = 0.7;
            lamp = new Bulb9 { Prop = Scene.Add("Lamp", -1.9, 0, 0.2) }; lamp.Prop.Scale = 1.7; lamp.Halo = Scene.Shape("FFE9A0", 0.35, true).Ball(0.75, 24); lamp.Halo.At = lamp.Prop.Place(new V3(0, 0.62, 0));
            tv = Scene.Shape("1F2937").Boxes(new[] { (new V3(-3.1, 0.25, 0.3), new V3(-0.7, 1.65, 0.42)), (new V3(-2.3, 0, 0.1), new V3(-1.5, 0.06, 0.6)), (new V3(-2, 0.06, 0.34), new V3(-1.8, 0.25, 0.4)) });
            screen = Scene.Shape("60A5FA", 1, true).Panel(2.2, 1.2); screen.At = new V3(-1.9, 0.95, 0.28);
            fridge = Scene.Shape("E5E7EB").Boxes(new[] { (new V3(-2.55, 0, 0), new V3(-1.25, 2, 0.9)) });
            fridgeLines = Scene.Shape("475569").Boxes(new[] { (new V3(-2.55, 1.33, -0.02), new V3(-1.25, 1.36, 0)), (new V3(-1.45, 0.8, -0.07), new V3(-1.38, 1.25, 0)), (new V3(-1.45, 1.45, -0.07), new V3(-1.38, 1.85, 0)) });
            box = Scene.Shape("F8FAFC").Boxes(new[] { (new V3(0.75, 0, 0.1), new V3(3.15, 2.1, 0.55)) }); glass = Scene.Shape("DDF2D5", 1, true).Boxes(new[] { (new V3(0.95, 1.22, 0.06), new V3(2.95, 1.66, 0.1)), (new V3(0.95, 0.35, 0.06), new V3(2.95, 0.79, 0.1)) });
            units = Plate("", 1.95, 1.44, 0.26); money = Plate("", 1.95, 0.57, 0.26); unitsName = Plate("Units (kWh)", 1.95, 1.84, 0.17); moneyName = Plate("", 1.95, 0.98, 0.17); name = Scene.Label("", -1.9, -0.02, -0.9, 0.22);
            kind = Choice("kind", "Kind of problem", Kinds, New);
            steps = new Ns9Steps(this, Random, "The next line", "Check this line"); steps.End = Finish;
            Button("new", "Another problem", New, true).Visible = () => steps.Finished;
            New(); Ask();
        }
        Sign Plate(string t, double x, double y, double size) { var s = Scene.Label(t, x, y, 0.02, size); s.Floats = false; return s; }

        public void New()
        {
            run = -1; var p = new Problem { Kind = kind.Index, Price = 2.5 + 0.5 * Random.Next(0, 4) }; now = p;
            if (p.Kind == 0) Cost(p); else if (p.Kind == 1) Voucher(p); else Save(p);
            foreach (var s in log) s.Text = ""; text.Text = Ns9Steps.Wrap(p.Text, 52); int line = 0;
            foreach (var m in p.Steps) { string l = m.Line; m.Then = () => log[line++].Text = l; }
            steps.Begin(p.Steps, p.Text);
        }

        static string Kw(double v) => Num(v, 3) + " kW"; static string Kwh(double v) => Num(v, 3) + " kWh"; static string H(double v) => Num(v, 2) + " h";
        /// <summary>A step with a number. Wrong values that look the same as another one are left out.</summary>
        static Ns9Move Step(string ask, double right, Func<double, string> show, string line, params (double v, string help)[] wrong)
        {
            var all = new List<(string, string)>(); foreach (var w in wrong) if (show(w.v) != show(right) && all.All(a => a.Item1 != show(w.v))) all.Add((show(w.v), w.help));
            return Ns9Steps.Move(ask, line, show(right), all.ToArray());
        }
        static Ns9Move ToKw(Thing t) => Step($"Change the power, {Num(t.Watts)} W, to kilowatts.", t.Watts / 1000.0, Kw, $"Power = {Num(t.Watts)} ÷ 1 000 = {Kw(t.Watts / 1000.0)}",
            (t.Watts, "That is still the number of watts. 1 kW is 1 000 W, so divide by 1 000."), (t.Watts / 100.0, "\"Kilo\" means 1 000, so divide by 1 000, not by 100."), (t.Watts / 10.0, "\"Kilo\" means 1 000, so divide by 1 000, not by 10."));

        void Cost(Problem p)
        {
            p.What = Things[Random.Next(Things.Length)]; var t = p.What; p.Hours = t.Watts >= 1500 ? Random.Next(1, 4) : t.Short == "Fridge" ? 24 : Random.Next(3, 9); p.Days = t.Watts >= 1500 ? Random.Next(2, 8) : 10 * Random.Next(1, 4);
            double kw = t.Watts / 1000.0, hours = p.Hours * p.Days; p.Energy = kw * hours; p.Answer = Math.Round(p.Energy * p.Price, 2);
            p.Text = $"A family uses {t.Name} of {Num(t.Watts)} W for {H(p.Hours).Replace(" h", p.Hours == 1 ? " hour" : " hours")} a day. One unit costs {Rand(p.Price)}. What does it cost for {p.Days} days?";
            p.Steps.Add(ToKw(t));
            p.Steps.Add(Step("How many hours is it on altogether?", hours, H, $"Time = {Num(p.Hours)} h × {p.Days} days = {H(hours)}", (p.Hours, "That is the time for one day. Multiply by the number of days."), (p.Hours + p.Days, "Multiply the hours by the days. Don't add them."), (p.Days, "That is the number of days. How many hours is that?")));
            p.Steps.Add(Step("How much energy does it use, in kWh?", p.Energy, Kwh, $"Energy = {Num(kw, 3)} kW × {Num(hours)} h = {Kwh(p.Energy)}", (kw * p.Hours, "That is the energy for one day. Use all the hours."), (t.Watts * hours, "Use the power in kilowatts, because the units are kWh."), (kw + hours, "Energy is power times time. Don't add.")));
            p.Steps.Add(Step("What does it cost?", p.Answer, Rand, $"Cost = {Num(p.Energy, 3)} kWh × {Rand(p.Price)} = {Rand(p.Answer)}", (p.Energy / p.Price, "Each unit costs " + Rand(p.Price) + ", so multiply."), (p.Price * kw, "That is the cost of one hour. Use the energy for all the hours."), (p.Price * hours, "That is right only for 1 kW. Use the energy in kWh.")));
        }

        void Voucher(Problem p)
        {
            p.What = Things[Random.Next(4)]; double kw = p.What.Watts / 1000.0; double whole = Random.Next(2, 9) * (kw >= 1 ? 2 : 10); p.Energy = Math.Round(kw * whole, 3); p.Hours = whole;
            p.Voucher = Math.Round(p.Energy * p.Price, 2); p.Answer = whole;
            p.Text = $"You buy a voucher of {Rand(p.Voucher)}. One unit costs {Rand(p.Price)}. For how many hours can you use {p.What.Name} of {Num(p.What.Watts)} W?";
            p.Steps.Add(Step("How many units (kWh) does the voucher buy?", p.Energy, Kwh, $"Units = {Rand(p.Voucher)} ÷ {Rand(p.Price)} = {Kwh(p.Energy)}", (p.Voucher * p.Price, "Each unit costs " + Rand(p.Price) + ". Divide to see how many units you get."), (p.Voucher, "That is the amount in rand. How many units can you buy with it?"), (p.Voucher - p.Price, "You can buy more than one unit. Divide, don't subtract.")));
            p.Steps.Add(ToKw(p.What));
            p.Steps.Add(Step("How many hours does it last?", whole, H, $"Time = {Num(p.Energy, 3)} kWh ÷ {Num(kw, 3)} kW = {H(whole)}", (p.Energy * kw, "Energy = power × time. So time = energy ÷ power."), (p.Energy / p.What.Watts, "Use the power in kilowatts."), (kw / p.Energy, "You turned the sum over. Time = energy ÷ power."), (p.Energy, "That is the number of units. The appliance doesn't use exactly 1 kWh in an hour.")));
        }

        void Save(Problem p)
        {
            p.What = Things[4]; p.Hours = Random.Next(4, 9); p.Days = 30; double t = p.Hours * p.Days, old = 0.06 * t, led = 0.01 * t; p.Energy = old - led; p.Answer = Math.Round(p.Energy * p.Price, 2);
            p.Text = $"An old bulb of 60 W and an LED bulb of 10 W are equally bright. A light is on for {Num(p.Hours)} hours a day for 30 days. One unit costs {Rand(p.Price)}. How much does the LED bulb save?";
            p.Steps.Add(Step("How much energy does the old bulb use?", old, Kwh, $"Old bulb: 0,06 kW × {Num(t)} h = {Kwh(old)}", (60 * t, "Change 60 W to kilowatts first."), (0.06 * p.Hours, "That is the energy for one day. Use 30 days."), (0.6 * t, "60 W is 0,06 kW: divide by 1 000.")));
            p.Steps.Add(Step("How much energy does the LED bulb use?", led, Kwh, $"LED bulb: 0,01 kW × {Num(t)} h = {Kwh(led)}", (10 * t, "Change 10 W to kilowatts first."), (0.01 * p.Hours, "That is the energy for one day. Use 30 days."), (0.1 * t, "10 W is 0,01 kW: divide by 1 000.")));
            p.Steps.Add(Step("How much energy does the LED bulb save?", p.Energy, Kwh, $"Saved: {Num(old, 3)} − {Num(led, 3)} = {Kwh(p.Energy)}", (old + led, "You save the difference, so subtract."), (led, "That is what the LED bulb uses."), (old, "That is what the old bulb uses. The LED bulb uses some too.")));
            p.Steps.Add(Step("How much money is that?", p.Answer, Rand, $"{Num(p.Energy, 3)} kWh × {Rand(p.Price)} = {Rand(p.Answer)} saved", (p.Energy / p.Price, "Multiply the units by the price of one unit."), (old * p.Price, "That is the whole cost of the old bulb. How much do you save?"), (led * p.Price, "That is what the LED bulb costs.")));
        }

        string Finish()
        {
            solved++; run = 0;
            return (now.Kind == 0 ? $"It costs {Rand(now.Answer)}." : now.Kind == 1 ? $"The voucher lasts {H(now.Answer)}." : $"The LED bulb saves {Rand(now.Answer)} in 30 days.") + " Watch the meter. " + steps.Went;
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 2.75 : 2.5, 1, phone ? 13.8 : 14, 0, 10);
            if (run >= 0 && run < 1) run = Math.Min(1, run + dt / 4); double k = Math.Max(0, run); string s = now.What.Short; bool on = run > 0 && run < 1 || run < 0;
            kettle.Visible = s == "Kettle"; heater.Visible = s == "Heater"; lamp.Prop.Visible = s.Contains("bulb"); lamp.Halo.Visible = lamp.Prop.Visible && on; tv.Visible = screen.Visible = s == "Television"; fridge.Visible = fridgeLines.Visible = s == "Fridge"; screen.Colour = on ? "60A5FA" : "334155";
            lamp.Prop["Filament"].Colour = on ? "FFF1B8" : "4A4038"; lamp.Prop["Filament"].Glow = on ? 1 : 0;
            name.Text = now.Kind == 2 ? "LED bulb, 10 W" : $"{s}, {Num(now.What.Watts)} W";
            if (now.Kind == 1) { units.Text = Kwh(Math.Round(now.Energy * (1 - k), 2)); money.Text = H(Math.Round(now.Answer * k, 1)); unitsName.Text = run < 0 ? "Units on the voucher" : "Units left"; moneyName.Text = "Time used"; if (run < 0 && steps.Done == 0) units.Text = "? kWh"; }
            else { units.Text = Kwh(Math.Round(now.Energy * k, 2)); money.Text = Rand(now.Answer * k); unitsName.Text = now.Kind == 2 ? "Units saved" : "Units used"; moneyName.Text = now.Kind == 2 ? "Money saved" : "Cost"; }
        }

        void Ask()
        {
            double price = 2.5 + 0.5 * Random.Next(0, 4); int h = Random.Next(2, 5), d = Random.Next(5, 11); double cost = Math.Round(1.5 * h * d * price, 2);
            Questions.Add(Ns9Ask.Number("Cost of an appliance", 3, $"An iron of 1 500 W is used for {h} hours a day for {d} days. One unit of electricity costs {Rand(price)}. Calculate the total cost.", cost, "rand",
                new[] { "Cost = power (kW) × time (h) × price", $"= 1,5 kW × {h * d} h × {Rand(price)}", $"= {Rand(cost)}" }, (cost * 1000, "watts", "Change the power to kilowatts first."), (Math.Round(cost / d, 2), "one-day", "That is the cost of one day."), (Math.Round(1.5 * h * d / price, 2), "divided", "Multiply by the price of one unit.")));
            double hours = 2 * Random.Next(3, 9), v = Math.Round(2 * hours * price, 2);
            Questions.Add(Ns9Ask.Number("How long a voucher lasts", 3, $"A voucher costs {Rand(v)} and one unit costs {Rand(price)}. For how many hours can a stove plate of 2 000 W be used?", hours, "h",
                new[] { $"Units = {Rand(v)} ÷ {Rand(price)} = {Num(2 * hours)} kWh", "Power = 2 000 ÷ 1 000 = 2 kW", $"Time = {Num(2 * hours)} ÷ 2 = {Num(hours)} h" }, (2 * hours, "units", "That is the number of units. Now divide by the power in kilowatts."), (4 * hours, "multiplied", "Time = energy ÷ power."), (2 * hours / 2000, "watts", "Use the power in kilowatts.")));
            Questions.Add(Ns9Ask.Pick("The unit on the meter", 1, "A prepaid meter counts kilowatt-hours (kWh). What does a kilowatt-hour measure?", "Kilowatt × hour is power × time. That is energy.",
                "The electrical energy that was used", ("The power of the appliance", "power-energy", "Power is measured in watts or kilowatts."), ("The time that it was on", "time", "Time is measured in hours."), ("The current in the wires", "current", "Current is measured in amperes.")));
            Questions.Add(Ns9Ask.Pick("Saving electricity", 2, "Which plan saves the most electrical energy in a month?", "A heater of 1 500 W uses far more than lights or a television, so one hour less each day saves the most: 45 kWh.",
                "Use a 1 500 W heater for one hour less each day", ("Switch off a 10 W LED bulb one hour earlier each day", "small-power", "Compare the power: 10 W is very small."), ("Watch a 100 W television for two hours less each day", "small-power", "Work it out: 0,1 kW × 2 h a day."), ("Charge a 5 W cellphone at work", "small-power", "A cellphone charger uses very little power.")));
        }
    }
}
