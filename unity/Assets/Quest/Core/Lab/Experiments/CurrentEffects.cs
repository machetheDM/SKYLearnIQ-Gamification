using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, the effects of an electric current: heating a wire, an electromagnet, and breaking down copper chloride. About 9 % of the November papers of
    /// 2022 to 2025; the electromagnet stands there as an investigation (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class CurrentEffects : Experiment, IGrade8
    {
        public static readonly string[] Kinds = { "Heating", "Electromagnet", "Copper chloride", "Explain" }, Cores = { "Iron nail", "Wooden pencil" };
        public static int Clips(double turns, double current, bool iron) => iron ? (int)Math.Round(turns * current / 10, MidpointRounding.AwayFromZero) : 0;
        public static double Heat(double current) => 20 + 90 * current * current;
        AtpForcesBoard board; LabChoice kind, core; LabSlider amps, turns; Grade8Trail trail; Shape wires, hot, nail, coil, clip, beaker, liquid, rodMinus, rodPlus, copper, flow; Sign title, foot, plusName, minusName, near; double warm = 20, held, plated, clock; int scene, round; readonly V3[] clips = new V3[12]; readonly double[] bubble = new double[14];
        public Grade8Trail Trail => trail; bool Explaining => kind.Index == 3; int At => Explaining ? scene : kind.Index; bool Iron => core.Index == 0; public int Held => Clips(turns.Value, amps.Value, Iron); public double Plated => plated; public double Warm => warm;

        public override string Id => "current-effects";
        public override string Title => "Three effects of an electric current";
        public override string Topic => "Energy transfer in electrical systems";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Show that a current can heat a wire, make a magnet and break down a compound, and find out what makes an electromagnet stronger.";
        public override string[] Method => new[] { "Choose Heating. Raise the current and watch the wire.", "Choose Electromagnet. Keep the current the same, change the number of turns, and count the paper clips. Record three rows.", "Now keep the turns the same and change the current. Record again.", "Put a wooden pencil in the coil in place of the nail.", "Choose Copper chloride, and see what forms at each rod." };
        public override (string, string)[] Variables => new[] { ("Independent", "The number of turns, or the current"), ("Dependent", "The number of paper clips that it holds"), ("Controlled", "The nail, and the one of the two that you don't change") };
        public override string[] Safety => new[] { "A wire with a large current burns you. Switch it off after a few seconds.", "Chlorine gas is poisonous. Work with very little, in a room with open windows, and don't smell it from close by.", "Never use the mains for these tests. Use cells." };
        public override string Model => "The electromagnet holds exactly as many clips as the rule gives. Real clips slip, so repeat a real test and use the average. The copper and the chlorine form faster here than in a real test.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board); title = board.Words("", 0, 3.3, 0.36); foot = board.Words("", 1.2, -3.45, 0.3, "1D4ED8");
            wires = pen.New("334155", 0.03); var l = new List<(V3, V3)> { Seg(-5.5, 0.35, -5.5, 2.5), Seg(-5.5, -0.35, -5.5, -2.9) }; for (int k = 0; k < 2; k++) { l.Add(Seg(-6.05, 0.35 - k * 0.45, -4.95, 0.35 - k * 0.45)); l.Add(Seg(-5.72, 0.1 - k * 0.45, -5.28, 0.1 - k * 0.45)); } cell = l; board.Words("+", -6.25, 0.6, 0.4, "DC2626"); board.Words("−", -6.25, -0.6, 0.4, "1D4ED8"); board.Words("cells", -4.3, 0.1, 0.28, "475569");
            hot = pen.New("94A3B8", 0.04); nail = pen.New("64748B", 0.03); coil = pen.New("B45309", 0.05); clip = pen.New("475569", 0.04); beaker = pen.New("334155", 0.05); liquid = pen.New("2DD4BF", 0.02); rodMinus = pen.New("1F2937", 0.03); rodPlus = pen.New("1F2937", 0.03); copper = pen.New("C2410C", 0.035); flow = pen.New("F59E0B", 0.06);
            minusName = board.Words("", 0, 0, 0.3); plusName = board.Words("", 0, 0, 0.3); near = board.Words("", 1.2, 0, 0.3, "475569");
            kind = Choice("kind", "What to do", Kinds, () => { if (Explaining) New(); else Reset(); }); amps = Slider("amps", "Current", 0, 3, 0.5, 0, "A", Tell); turns = Slider("turns", "Turns of wire", 10, 40, 10, 10, "", Tell); core = Choice("core", "Inside the coil", Cores, Tell); amps.Visible = () => !Explaining; turns.Visible = core.Visible = () => kind.Index == 1;
            trail = new Grade8Trail(this, Random, () => Explaining, "Next one", New); Read("Current", () => Num(amps.Value, 1) + " A"); Read("Result", () => At == 0 ? Num(Math.Round(warm / 10) * 10, 0) + " °C" : At == 1 ? $"{Held} clip{(Held == 1 ? "" : "s")}" : plated > 0.05 ? "Copper and chlorine" : "No change yet");
            Table.Columns = new[] { new Column("Core"), new Column("Turns", "", 0), new Column("Current", "A", 1), new Column("Paper clips", "", 0) }; Table.Needed = 4; Table.MaxRows = 10; for (int i = 0; i < 14; i++) bubble[i] = i / 14.0; Reset(); Ask();
        }
        List<(V3, V3)> cell;

        void Reset() { amps.Value = 0; turns.Value = 10; core.Index = 0; warm = 20; held = plated = 0; for (int i = 0; i < 12; i++) clips[i] = Lying(i); Tell(); }
        void Tell()
        {
            double i = amps.Value; Message = At == 0 ? (i == 0 ? "Raise the current and watch the thin wire." : i < 2 ? "The wire gets hot. Electrical energy becomes heat." : i < 3 ? "The wire starts to glow: heat and light." : "The wire is red hot, like the element of a heater.")
                : At == 1 ? (!Iron ? "Wood does not become a magnet. The coil alone is too weak to lift a clip." : i == 0 ? "No current, no magnet. Raise the current." : $"The nail is a magnet and holds {Held} clip{(Held == 1 ? "" : "s")}. Change one thing at a time.") : i == 0 ? "Blue-green copper chloride solution, with two carbon rods. Raise the current." : "Brown copper forms on the negative rod. Bubbles of chlorine gas form at the positive rod.";
        }
        static V3 Lying(int i) => new V3(2.5 + i % 6 * 0.6, -2.75, 0);

        // ── Explain ──────────────────────────────────────────────────────────────────────

        public void New() => Make(round++ % 4);
        /// <summary>0 heating, 1 electromagnet, 2 copper chloride, 3 the fuse.</summary>
        public void Make(int which)
        {
            trail.Clear(); scene = which == 3 ? 0 : which; Reset();
            if (which == 0)
            {
                trail.Add("A large current goes through the thin wire. Which energy change takes place?", "electrical energy becomes heat.", "Electrical energy becomes heat", ("Heat becomes electrical energy", "The cells give the energy. In which form does it arrive at the wire?"), ("Chemical energy becomes movement", "Nothing turns here. What do you feel near the wire?")).Then = () => amps.Value = 2;
                trail.Add("Why does the thin wire get hot and the thick wires stay cool?", "the thin wire has a larger resistance.", "The thin wire has a larger resistance", ("More current goes through the thin wire", "They are in series, so the current is the same everywhere."), ("The thin wire is closer to the cells", "Its place in the circuit makes no difference."));
                trail.Add("Which appliance uses this effect?", "a kettle has a heating element like this wire.", "A kettle", ("A fan", "A fan is made to turn. It uses the magnetic effect."), ("A television remote", "It gets no warmer when you use it.")).Then = () => amps.Value = 3;
            }
            else if (which == 1)
            {
                turns.Value = 20; trail.Add("What does the nail become when a current flows through the coil?", "the nail becomes a magnet: an electromagnet.", "A magnet", ("A cell", "A cell gives energy. This nail attracts paper clips."), ("Nothing, because the wire is covered", "The plastic stops the current, but not the magnetism.")).Then = () => amps.Value = 1.5;
                trail.Add("What happens to the clips when the current is switched off?", "without a current there is no magnet, so the clips fall.", "They fall, because the nail is no longer a magnet", ("They stay, because iron is always a magnet", "An electromagnet works only while there is a current."), ("They are pushed away", "Without a current there is no force on them at all.")).Then = () => amps.Value = 0;
                trail.Add("How can the electromagnet be made stronger?", "more turns, a larger current and an iron core make it stronger.", "With more turns of wire or a larger current", ("With a wooden core", "Try the pencil: it holds no clips."), ("With fewer turns of wire", "Compare your rows for 10 and 40 turns.")).Then = () => { amps.Value = 2; turns.Value = 40; };
                trail.Add("Where is an electromagnet useful?", "in a scrap yard the crane lifts cars, and drops them when the current is switched off.", "In a scrap yard crane that lifts and drops cars", ("In a compass", "A compass needle must always be a magnet."), ("In a toaster, to brown the bread", "The bread is browned by the heating effect."));
            }
            else if (which == 2)
            {
                trail.Add("A current goes through copper chloride solution. What happens at the negative rod?", "brown copper forms on the negative rod.", "Brown copper forms on it", ("Chlorine gas bubbles off", "Chlorine forms at the other rod."), ("The rod melts", "Look at the colour of the rod.")).Then = () => amps.Value = 2;
                trail.Add("What forms at the positive rod?", "bubbles of chlorine gas form at the positive rod.", "Bubbles of chlorine gas", ("Copper", "Copper is brown and forms on the negative rod."), ("Steam", "The solution does not boil. It smells like a swimming pool."));
                trail.Add("What did the current do to the copper chloride?", "it broke a compound down into its elements: copper and chlorine.", "It broke the compound down into its elements", ("It mixed copper with chlorine", "They were joined at the start. What are they now?"), ("It only heated the solution", "New substances formed, so this is a chemical change."));
                trail.Add("Where is this effect used?", "a thin layer of a metal is put on another metal: electroplating.", "To cover cheap metal with a layer of silver or copper", ("To boil water", "That is the heating effect."), ("To ring a bell", "That is the magnetic effect."));
            }
            else
            {
                trail.Add("A fuse holds a thin wire like this one. What happens when the current is too large?", "the wire gets so hot that it melts.", "The wire gets hot and melts", ("The wire becomes a magnet and bends", "It is the heat that matters here."), ("The wire makes the current smaller", "It can't. It has one safe thing left to do.")).Then = () => amps.Value = 3;
                trail.Add("Why does that protect the house?", "the circuit is broken, so the current stops.", "The circuit is broken and the current stops", ("The heat goes back to the power station", "Think of the path of the current. Is it still complete?"), ("The current finds another wire", "The fuse is in series, so there is no other path.")).Then = () => amps.Value = 0;
                trail.Add("Your fuse keeps melting. What should you do?", "find the fault, such as too many appliances on one plug.", "Switch off and find the fault", ("Use a thick wire in its place", "A thick wire won't melt. Then the wires in the wall can burn."), ("Hold the fuse in place with your hand", "Never touch it: the current can kill you."));
            }
            trail.Start();
        }

        // ── The scene ────────────────────────────────────────────────────────────────────

        static void Rect(Shape s, double x0, double y0, double x1, double y1) => s.Fill(new[] { new V3(x0, y0, 0), new V3(x0, y1, 0), new V3(x1, y1, 0), new V3(x1, y0, 0) }, new V3(0, 0, -1));
        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); clock += dt; int at = At; double i = amps.Value; bool on = i > 0; var road = new List<V3>();
            hot.Visible = at == 0; nail.Visible = coil.Visible = clip.Visible = at == 1; foreach (var s in new[] { beaker, liquid, rodMinus, rodPlus, copper }) s.Visible = at == 2; plusName.Visible = minusName.Visible = at == 2; title.Text = new[] { "A thin wire with a large resistance", "A coil of wire around " + (Iron ? "an iron nail" : "a wooden pencil"), "Copper chloride solution" }[at];
            var l = new List<(V3, V3)>(cell); Scene.Dots.Clear();
            if (at == 0)
            {
                warm = Ease(warm, Heat(i), 2, dt); l.AddRange(new[] { Seg(-5.5, 2.5, -1.6, 2.5), Seg(-1.6, 2.5, -1.6, 0), Seg(-5.5, -2.9, 4.0, -2.9), Seg(4.0, -2.9, 4.0, 0) }); var z = new List<V3>(); for (int k = 0; k <= 56; k++) z.Add(new V3(-1.6 + 5.6 * k / 56, 0.42 * Math.Sin(k * Math.PI / 4), 0)); double g = (warm - 20) / 810; hot.Colour = g < 0.35 ? Mix("94A3B8", "991B1B", g / 0.35) : Mix("991B1B", "FB923C", (g - 0.35) / 0.65); hot.Bright = g > 0.35; Draw(hot, Enumerable.Range(0, 56).Select(k => (z[k], z[k + 1])), 0.1);
                near.Text = g < 0.1 ? "cool" : g < 0.35 ? "hot" : g < 0.9 ? "it starts to glow" : "red hot"; near.At = board.At(1.2, 1.1, 0.05); road.AddRange(new[] { new V3(-5.5, 0.35, 0), new V3(-5.5, 2.5, 0), new V3(-1.6, 2.5, 0), new V3(-1.6, 0, 0), new V3(4, 0, 0), new V3(4, -2.9, 0), new V3(-5.5, -2.9, 0), new V3(-5.5, -0.35, 0) });
            }
            else if (at == 1)
            {
                const double ny = 1.3; int n = (int)turns.Value; double x0 = -0.9, x1 = x0 + 2.6; l.AddRange(new[] { Seg(-5.5, 2.5, x0, 2.5), Seg(x0, 2.5, x0, ny + 0.32), Seg(-5.5, -2.9, x1, -2.9), Seg(x1, -2.9, x1, ny - 0.32) }); nail.Colour = Iron ? "64748B" : "D6A76C"; Rect(nail, -2.0, ny - 0.17, 4.4, ny + 0.17);
                Draw(coil, Enumerable.Range(0, n).SelectMany(k => new[] { Seg(x0 + 2.6 * k / n, ny + 0.33, x0 + 2.6 * (k + 0.55) / n, ny - 0.33) }), n > 30 ? 0.04 : 0.055); int hold = Held; var c = new List<(V3, V3)>();
                for (int k = 0; k < 12; k++) { var home = k < hold ? new V3(3.15 + k % 4 * 0.36, ny - 0.5 - k / 4 * 0.66, 0) : Lying(k); clips[k] = dt > 0 ? clips[k] + (home - clips[k]) * (1 - Math.Exp(-5 * dt)) : home; var q = clips[k]; c.AddRange(Box(q.X - 0.1, q.Y - 0.28, q.X + 0.1, q.Y + 0.28)); } Draw(clip, c, 0.045); near.Text = Iron && on ? "magnet" : Iron ? "iron nail" : "wood"; near.At = board.At(-2.9, ny, 0.05);
                road.AddRange(new[] { new V3(-5.5, 0.35, 0), new V3(-5.5, 2.5, 0), new V3(x0, 2.5, 0), new V3(x0, ny, 0), new V3(x1, ny, 0), new V3(x1, -2.9, 0), new V3(-5.5, -2.9, 0), new V3(-5.5, -0.35, 0) });
            }
            else
            {
                plated = Math.Min(1, plated + dt * i * 0.05); l.AddRange(new[] { Seg(-5.5, 2.5, 3.0, 2.5), Seg(3.0, 2.5, 3.0, 1.7), Seg(-5.5, -2.9, -2.6, -2.9), Seg(-2.6, -2.9, -2.6, 2.1), Seg(-2.6, 2.1, -0.6, 2.1), Seg(-0.6, 2.1, -0.6, 1.7) }); Draw(beaker, new[] { Seg(-1.9, 1.0, -1.9, -2.7), Seg(-1.9, -2.7, 4.3, -2.7), Seg(4.3, -2.7, 4.3, 1.0) }, 0.1); liquid.Colour = Mix("2DD4BF", "CCFBF1", 0.75 * plated); Rect(liquid, -1.85, -2.65, 4.25, 0.3);
                Rect(rodMinus, -0.78, -1.75, -0.42, 1.7); Rect(rodPlus, 2.82, -1.75, 3.18, 1.7); double t = 0.02 + 0.2 * plated; copper.Visible = at == 2 && plated > 0.02; Rect(copper, -0.78 - t, -1.75 - t, -0.42 + t, 0.25); minusName.Text = plated > 0.05 ? "− copper" : "−"; plusName.Text = plated > 0.05 ? "+ chlorine gas" : "+"; minusName.At = board.At(-0.6 + 1.05, 1.35, 0.05); plusName.At = board.At(3.0 + 1.5, 1.35, 0.05); near.Text = "copper chloride solution"; near.At = board.At(1.2, -2.35, 0.05);
                for (int k = 0; k < 14; k++) { if (on) bubble[k] += dt * (0.3 + 0.1 * (k % 4)) * (0.5 + i / 3); if (bubble[k] > 1) bubble[k] -= 1; if (on && plated > 0.01) Scene.Dots.Add(new Dot { At = board.At(3.0 + (k % 2 == 0 ? -1 : 1) * (0.28 + 0.07 * (k % 3)), -1.7 + 1.95 * bubble[k], 0.12), Size = 0.075, Alpha = 1, Colour = "BEF264" }); }
                road.AddRange(new[] { new V3(-5.5, 0.35, 0), new V3(-5.5, 2.5, 0), new V3(3.0, 2.5, 0), new V3(3.0, 1.7, 0) });
            }
            near.Visible = near.Text != ""; Draw(wires, l, 0.075); foot.Text = on ? new[] { "Heating effect", "Magnetic effect", "Chemical effect" }[at] : "No current"; foot.Colour = on ? "1D4ED8" : "94A3B8"; flow.Visible = on && at < 2;
            if (flow.Visible)
            {   // arrows along the wires show the current
                var a = new List<(V3, V3)>(); double whole = 0; for (int k = 1; k < road.Count; k++) whole += (road[k] - road[k - 1]).Length; for (int j = 0; j < 9; j++) { double s = (clock * i * 0.8 + j * whole / 9) % whole; for (int k = 1; k < road.Count; k++) { double d = (road[k] - road[k - 1]).Length; if (s > d) { s -= d; continue; } var u = (road[k] - road[k - 1]).Unit; var p = road[k - 1] + u * s; a.AddRange(Head(p - u * 0.3, p, 0.24)); break; } } Draw(flow, a, 0.07);
            }
        }

        protected override Cell[] Measure()
        {
            if (kind.Index != 1) { Message = "Choose Electromagnet to record."; return null; } if (amps.Value == 0) { Message = "Raise the current first."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Cores[core.Index] && r[1].Number == turns.Value && r[2].Number == amps.Value)) { Message = "You already have this row. Change one thing."; return null; } Message = "Recorded. Change only one thing for the next row."; return new Cell[] { Cores[core.Index], turns.Value, amps.Value, Held };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Three effects", Marks = 4, Ask = "Which effect of a current does each one use?",
                Gaps = new Gaps { Heads = new[] { "Use", "Effect" }, Rows = new[] { "An electric stove | [0]", "A scrap yard crane | [1]", "Covering a spoon with silver | [2]", "A fuse that melts | [3]" }, All = new[] { new Gap("Heating", "Magnetic", "Chemical") { Help = "What does a stove plate do?" }, new Gap("Magnetic", "Heating", "Chemical") { Help = "It lifts iron and steel." }, new Gap("Chemical", "Heating", "Magnetic") { Help = "Think of the copper on the rod." }, new Gap("Heating", "Magnetic", "Chemical") { Help = "What makes a wire melt?" } } }, Why = "Hot wires, magnets and new substances: three effects of the same current."
            });
            Questions.Add(new Question
            {
                Concept = "A fair test", Marks = 2, Ask = "You want to know how the number of turns changes the strength of an electromagnet. What must you keep the same?", Options = new[] { "The current and the nail", "The number of paper clips that it holds", "The number of turns", "Nothing: change everything and see" }, Why = "If the current changes too, you can't tell which of the two made the difference.",
                Slips = { new Slip { Option = 1, Code = "dependent-controlled", Help = "That is what you count: the dependent variable." }, new Slip { Option = 2, Code = "independent-controlled", Help = "That is what you change: the independent variable." } }
            });
            int k = Random.Next(2, 5);
            Questions.Add(new Question
            {
                Concept = "Read the pattern", Marks = 2, Ask = $"With 10 turns an electromagnet holds {k} clips. The current stays the same. About how many clips does it hold with 20 turns?", Options = new[] { $"{2 * k}", $"{k}", $"{k + 10}", "0" }, Why = "Twice as many turns make this magnet twice as strong.",
                Slips = { new Slip { Option = 1, Code = "turns-no-effect", Help = "Compare your rows for 10 and 20 turns." }, new Slip { Option = 2, Code = "added", Help = "Look at how the clips grow in your table, not at how many turns were added." } }
            });
            Questions.Add(new Question
            {
                Concept = "Copper chloride", Marks = 2, Ask = "Where does the copper form when a current goes through copper chloride solution?", Options = new[] { "On the negative rod", "On the positive rod", "At the bottom of the beaker", "On both rods" }, Why = "Copper forms on the negative rod, and chlorine gas at the positive rod.",
                Slips = { new Slip { Option = 1, Code = "rods-swapped", Help = "Bubbles form there. What gas is that?" } }
            });
        }
    }
}
