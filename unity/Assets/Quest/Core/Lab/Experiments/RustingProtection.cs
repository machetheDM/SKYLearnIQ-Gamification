using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The stern of a steel ship in Table Bay with different kinds of protection. 1 unit is 1 m and one second is four
    /// months. Steel in sea water loses about 0,13 mm a year, more next to copper, and none while zinc protects it.
    /// </summary>
    public class RustingProtection : Experiment
    {
        static readonly string[] Kinds = { "None", "Paint", "Zinc coat", "Zinc blocks", "Paint and zinc blocks", "Copper plate" };
        const int None = 0, Paint = 1, Galvanised = 2, Blocks = 3, Both = 4, Copper = 5;
        double years, lost, zinc, coat, creep, phase;
        readonly double[] rust = new double[7];
        bool sailing, scraped;
        Prop ship; Shape sea;
        LabChoice kind;
        Emitter ions, brown;
        Sign flow, dissolving;

        public override string Id => "rusting-protection";
        public override string Title => "Stop a ship's hull from rusting";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Compare ways to protect a steel hull in sea water, and explain them with reduction potentials.";
        public override string[] Method => new[]
        {
            "Let a hull with no protection stay in the sea for ten years.", "Choose a kind of protection and let time pass again. Watch where the electrons go.", "Scrape the hull against the quay. Which kinds still protect it?",
            "Record a hull whenever you want to compare it with the others."
        };
        public override string[] Safety => new[] { "Never stand under a ship in a dry dock without a hard hat and permission.", "Grinding old paint makes poisonous dust. Workers wear masks." };
        public override string Model => "One second is four months. The rates are typical for sea water. The electrons are drawn on the hull; really they move inside the steel. A whole ship is too large to dip in molten zinc. Bolts, ladders, buoys and roofs get a zinc coat, and it works in the same way.";
        public override string[] DataSheet => new[] { "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "O₂ + 2H₂O + 4e⁻ ⇌ 4OH⁻: +0,40 V" };

        protected override void Build()
        {
            Scene.Room = "HarbourView";
            Scene.Look(-0.75, 2.45, 0, 15.5, 6, 5);
            ship = Scene.Add("ShipStern"); ship.Tap = "time";
            sea = Scene.Block("2F86A8", 0.3); sea.At = new V3(-1, 0.02, 2.6); sea.Scale = new V3(40, 2.98, 11.6);
            ions = Scene.Emit(new Emitter { Size = 0.045, Life = 2.2, Speed = new V3(0, -0.06, -0.4), Wander = 0.12, Alpha = 0.95 });
            brown = Scene.Emit(new Emitter { Size = 0.03, Grow = 0.02, Life = 2.6, Speed = new V3(0, -0.22, -0.1), Wander = 0.1, Colour = "9A5A2A", Alpha = 0.5 });
            flow = Scene.Label("", 0, 0, 0, 0.22, "8A5A00"); dissolving = Scene.Label("", 0, 0, 0, 0.22);

            kind = Choice("kind", "Protection", Kinds, () => { NewHull(); Message = First; });
            var time = Button("time", "Let time pass", () => { sailing = !sailing; if (sailing) Message = "Watch the hull below the water."; }, true);
            time.Text = () => sailing ? "Pause" : years == 0 ? "Let time pass" : "Let more time pass"; time.Enabled = () => years < 15;
            Button("scrape", "Scrape the hull", () => { scraped = true; Message = "The coat is gone along the scrape, and bare steel touches the sea water."; }).Enabled = () => !scraped && (kind.Index == Paint || kind.Index == Both || kind.Index == Galvanised);
            var fit = Button("fit", "Fit new zinc blocks", () => { zinc = 1; Message = "New zinc blocks are bolted to the steel."; }); fit.Visible = () => HasBlocks; fit.Enabled = () => zinc < 0.5;
            Read("Time in the sea", () => Redox.Fixed(years, 1) + " years");
            Read("Steel lost at the worst place", () => Redox.Fixed(lost, 1) + " mm");
            Read("Zinc left", () => HasBlocks ? Num(zinc * 100, 0) + "%" : kind.Index == Galvanised ? Num(coat * 100, 0) + "%" : "no zinc");
            Table.Columns = new[] { new Column("Protection"), new Column("Scraped"), new Column("Time", "years", 1), new Column("Steel lost", "mm", 1) };
            Table.Needed = 0; Table.MaxRows = 12;
            NewHull();
            Message = First;
            Ask(); Questions.Shuffle(Random);
        }

        bool HasBlocks => kind.Index == Blocks || kind.Index == Both;
        string First => new[]
        {
            "Bare steel in sea water. Let time pass.", "Paint keeps water and oxygen away from the steel.", "The steel has a thin coat of zinc. This is called galvanising.",
            "Four blocks of zinc are bolted to the bare steel.", "Most real ships use both paint and zinc blocks.", "Someone has bolted a copper plate to the bare steel."
        }[kind.Index];

        void NewHull()
        {
            sailing = scraped = false; years = lost = creep = 0; zinc = coat = 1; Array.Clear(rust, 0, 7); ions.Clear(); brown.Clear();
        }

        /// <summary>True while zinc gives its electrons to the steel.</summary>
        bool Sacrifice => HasBlocks && zinc > 0.02 || kind.Index == Galvanised && coat > 0.02;
        bool Bare => kind.Index == None || kind.Index == Blocks || kind.Index == Copper || kind.Index == Galvanised && coat <= 0.02;

        protected override void Tick(double dt)
        {
            if (sailing)
            {
                double step = dt / 3; years += step;
                bool safe = Sacrifice, before = safe;
                if (HasBlocks) zinc = Math.Max(0, zinc - step / (kind.Index == Both ? scraped ? 6 : 9 : 4));     // paint leaves less steel to protect
                if (kind.Index == Galvanised) coat = Math.Max(0, coat - step / (scraped ? 7 : 8));
                safe = Sacrifice;
                if (before && !safe) Message = "The zinc is used up. The steel now starts to rust.";
                if (!safe && Bare)
                {
                    lost += step * (kind.Index == Copper ? 0.6 : 0.13);
                    for (int i = 0; i < 7; i++) rust[i] = Math.Min(1, rust[i] + step * (kind.Index == Copper && (i == 2 || i == 3) ? 0.42 : 0.11 + 0.012 * i));
                }
                else if (!safe && scraped) { lost += step * 0.2; creep = Math.Min(1, creep + step / 7); }
                if (years >= 15) { sailing = false; Message = "Fifteen years have passed. Record this hull, or try another kind of protection."; }
            }
            Draw(dt);
        }

        void Draw(double dt)
        {
            double worst = rust.Average();
            string steel = Mix("8B9299", "8C6A50", Math.Min(1, worst * 0.85));
            ship["Under"].Colour = kind.Index == Paint || kind.Index == Both ? "8E2F2A" : kind.Index == Galvanised ? Mix(steel, "BCC6CC", Math.Min(1, coat * 4)) : steel;
            double[] size = { 1, 0.95, 1, 1, 0.9, 0.9, 1 };
            for (int i = 0; i < 7; i++)
            {
                var p = ship["Rust" + (i + 1)]; p.Visible = rust[i] > 0.02;
                double k = size[i] * Math.Sqrt(rust[i]) * (kind.Index == Copper && (i == 2 || i == 3) ? 1.25 : 1); p.Scale = new V3(k, k, 1);
            }
            ship["Scrape"].Visible = scraped; ship["Scrape"].Colour = Mix("C9CED6", "A5632F", Math.Min(1, creep * 5));
            ship["Creep"].Visible = creep > 0.01; ship["Creep"].Colour = "C4622C"; ship["Creep"].Scale = new V3(0.75 + 0.35 * creep, 0.3 + 1.1 * creep, 1);
            for (int i = 1; i <= 4; i++) { var z = ship["Zinc" + i]; z.Visible = HasBlocks && zinc > 0.02; double k = 0.35 + 0.65 * zinc; z.Scale = new V3(k, k, 0.4 + 0.6 * zinc); z.Colour = Mix("8F989E", "C3CAD0", zinc); }
            ship["Copper"].Visible = kind.Index == Copper; ship["Copper"].Colour = "F5924E";

            Scene.Dots.Clear(); flow.Text = dissolving.Text = ""; ions.Rate = brown.Rate = 0;
            bool active = sailing && (Sacrifice && (Bare || scraped || HasBlocks) || Bare || scraped);
            if (!active) return;
            phase += dt * 1.4;
            V3 At(string name) => ship.Anchor(name) - new V3(0, 0, 0.1);
            tick = (tick + 1) % 4;
            if (HasBlocks && zinc > 0.02)
            {
                // Zinc is the anode: its electrons go to the steel, which becomes the cathode.
                foreach (var (from, to) in new[] { ("Zinc1", "SpotC"), ("Zinc2", "SpotD"), ("Zinc4", "SpotA"), ("Zinc1", "SpotB") }) Go(At(from), At(to), 5);
                Leave(At("Zinc" + (tick + 1)), "9AA5AD", "Zn²⁺", At("Zinc1") + new V3(0.1, -0.55, -0.2));
                Name(V3.Lerp(At("Zinc1"), At("SpotB"), 0.55) + new V3(0, 0.38, -0.1));
            }
            else if (kind.Index == Galvanised && coat > 0.02)
            {
                if (scraped) { V3 c = At("Scrape"); for (int i = 0; i < 4; i++) Go(c + new V3(i % 2 == 0 ? -0.95 : 0.95, i < 2 ? 0.42 : -0.42, 0), c + new V3(i % 2 == 0 ? -0.35 : 0.35, 0, 0), 4); Name(c + new V3(0, 0.6, -0.1)); }
                Leave(At("Scrape") + new V3(1.3 * Math.Sin(phase * 5), 0.45 * Math.Cos(phase * 3), 0), "9AA5AD", "Zn²⁺", At("Scrape") + new V3(1.35, -0.55, -0.2));
            }
            else if (kind.Index == Copper)
            {
                // The steel is the anode and gives electrons to the copper.
                Go(At("SpotC"), At("Copper"), 5); Go(At("SpotD"), At("Copper"), 5); Go(At("SpotB"), At("Copper"), 6);
                Leave(At(tick % 2 == 0 ? "SpotC" : "SpotD"), "6E9C62", "Fe²⁺", At("SpotC") + new V3(0, -0.6, -0.2)); Name(At("Copper") + new V3(0, 0.55, -0.1));
            }
            else
            {
                // One part of the steel is the anode and the metal around it is the cathode.
                foreach (var s in scraped && !Bare ? new[] { "Scrape" } : new[] { "SpotA", "SpotC", "SpotE" }) { Go(At(s), At(s) + new V3(0.75, 0.22, 0), 4); Go(At(s), At(s) + new V3(-0.75, 0.16, 0), 4); }
                string spot = scraped && !Bare ? "Scrape" : new[] { "SpotA", "SpotC", "SpotE", "SpotC" }[tick];
                Leave(At(spot), "6E9C62", "Fe²⁺", At(scraped && !Bare ? "Scrape" : "SpotC") + new V3(0, -0.5, -0.2)); Name(At(scraped && !Bare ? "Scrape" : "SpotA") + new V3(0.2, 0.55, -0.1));
            }
            brown.At = ions.At; brown.Rate = Sacrifice ? 0 : 7;
        }
        int tick;

        void Go(V3 from, V3 to, int count) => Redox.Along(Scene.Dots, new[] { from, V3.Lerp(from, to, 0.5) - new V3(0, 0, 0.05), to }, phase, count, Redox.Electron, 0.055, true);
        void Leave(V3 at, string colour, string name, V3 label) { ions.At = at; ions.Colour = colour; ions.Rate = 14; dissolving.Text = name; dissolving.At = label; }
        void Name(V3 at) { flow.Text = "electrons"; flow.At = at; }

        protected override Cell[] Measure()
        {
            if (years == 0) { Message = "Let time pass before you record this hull."; return null; }
            Message = "Recorded. Compare it with another kind of protection.";
            return new Cell[] { kind.Picked, scraped ? "Yes" : "No", Math.Round(years, 1), Math.Round(lost, 1) };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What rusting needs", Marks = 1, Ask = "Which substances must reach the steel before it can rust?",
                Options = new[] { "Oxygen and water", "Only water", "Only oxygen", "Carbon dioxide and salt" }, Right = 0, Why = "Iron is oxidised to Fe²⁺, and oxygen with water takes the electrons. Salt makes this faster because it helps the water to conduct."
            });
            Questions.Add(new Question
            {
                Concept = "Half-reaction of the iron", Marks = 2, Ask = "Which half-reaction takes place where the steel dissolves?",
                Options = new[] { "Fe → Fe²⁺ + 2e⁻", "Fe²⁺ + 2e⁻ → Fe", "O₂ + 2H₂O + 4e⁻ → 4OH⁻", "Fe³⁺ + e⁻ → Fe²⁺" }, Right = 0,
                Why = "Iron loses electrons, so it is oxidised. This part of the steel is the anode. The electrons move through the steel to a place where oxygen takes them.",
                Slips = { new Slip { Option = 1, Code = "reduction-of-iron", Help = "This makes iron metal. Does rusting make iron or use it?" }, new Slip { Option = 2, Code = "cathode-reaction", Help = "This happens too, but at the cathode. What happens to the iron?" } }
            });
            Questions.Add(new Question
            {
                Concept = "How zinc blocks protect", Marks = 2, Ask = "Why do zinc blocks protect the steel hull?",
                Options = new[] { "Zinc is a stronger reducing agent, so it is oxidised instead of the iron", "Zinc is a stronger oxidising agent, so it takes electrons from the iron", "Zinc covers the whole hull and keeps the water out", "Zinc does not react with sea water" }, Right = 0,
                Why = "Zinc has the more negative reduction potential (−0,76 V against −0,44 V). It is the anode and gives electrons to the steel, so it is called a sacrificial anode.",
                Slips = { new Slip { Option = 1, Code = "agents-swapped", Help = "If zinc took electrons from the iron, the iron would dissolve faster." }, new Slip { Option = 2, Code = "zinc-as-paint", Help = "The blocks cover only a small part of the hull." }, new Slip { Option = 3, Code = "zinc-inert", Help = "Look at the blocks after a few years. What has happened to them?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Steel and copper together", Marks = 2, Ask = "Why does the steel dissolve faster next to a copper plate?",
                Options = new[] { "Steel and copper form a cell in which the steel is the anode", "Copper ions dissolve the paint", "Copper is the anode and gives electrons to the steel", "The copper keeps the steel warm" }, Right = 0,
                Why = "Iron is a stronger reducing agent than copper, so iron is oxidised. Its electrons go to the copper, where oxygen takes them.",
                Slips = { new Slip { Option = 2, Code = "wrong-anode", Help = "Which has the more negative reduction potential, iron or copper?" } }
            });
            Questions.Add(new Question
            {
                Concept = "A scratched coat", Marks = 2, Ask = "A painted gate and a galvanised gate at the coast are both scratched down to the steel. Which one rusts at the scratch first, and why?",
                Options = new[] { "The painted gate: paint can't give electrons to the steel, but zinc can", "The galvanised gate: the zinc makes the iron lose electrons", "Both at the same time: the steel is bare on both", "Neither: the scratch is too small" }, Right = 0,
                Why = "Paint is only a barrier. The zinc around a scratch still acts as the anode, so the bare steel stays the cathode and does not rust.",
                Slips = { new Slip { Option = 1, Code = "agents-swapped", Help = "Which metal is oxidised more easily, zinc or iron?" }, new Slip { Option = 2, Code = "zinc-as-paint", Help = "Scrape both kinds of coat and compare them." } }
            });
        }
    }
}
