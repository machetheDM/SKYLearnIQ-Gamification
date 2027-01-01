using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, series and parallel circuits, the largest topic of the Terms 3 and 4 exam (14.5 %, see docs/natural-sciences-grade-9-plan.md).
    /// The papers ask the same thing again and again: change one thing in a circuit, and say what each meter and bulb does. The learner
    /// first predicts, then makes the change on the bench and sees, then chooses the cause. Two known mistakes have their own places:
    /// "the first bulb uses up the current" (move the ammeter past the bulbs) and mixing up an open and a closed switch.
    /// </summary>
    public class Ns9CircuitPredictor : Ns9CircuitBench
    {
        public static readonly string[] Trends = { "Choose", "Increases", "Decreases", "Stays the same", "Becomes zero" };

        public class Change { public string Name, Result; public Action<State> Do; public string Right, RightWhy; public (string, string)[] Wrong; }
        static Change C(string name, string result, Action<State> act, string right, params (string, string)[] wrong) => new Change { Name = name, Result = result, Do = act, Right = right, Wrong = wrong };
        const string UsesUp = "The bulbs don't use up the current. They change its energy into light and heat, and the same current goes back to the cells.";
        public static readonly Change[] Series =
        {
            C("Add one more bulb in series", "one more bulb in series", s => s.Bulbs++, "One more bulb gives more resistance, so the current is smaller.",
                ("One more bulb uses up more of the current.", UsesUp), ("The cells give the same current to every circuit.", "Cells give the same potential difference. The current depends on the resistance too.")),
            C("Add one more cell in series", "one more cell in series", s => s.Cells++, "One more cell gives a larger potential difference, so the current is larger.",
                ("One more cell makes the resistance smaller.", "The resistance is in the bulbs, and they did not change."), ("One more cell has more current stored in it.", "A cell stores chemical energy, not current.")),
            C("Open the switch", "the switch is open", s => s.Closed = false, "An open switch leaves a gap, so there is no complete path for the current.",
                ("An open switch lets the current through.", "Think of a drawbridge, not a tap. An open switch leaves a gap in the path."), ("The bulbs before the switch still use the current.", "In a series circuit, a gap anywhere stops the current everywhere.")),
            C("Move the ammeter to the other side of the bulbs", "the ammeter past the bulbs", s => s.Past = true, "The current is the same everywhere in a series circuit.",
                ("The bulbs used up some of the current before it reached the ammeter.", UsesUp), ("An ammeter only works next to the cells.", "An ammeter works anywhere in the path.")),
        };
        public static readonly Change[] Parallel =
        {
            C("Add one more bulb in parallel", "one more bulb in parallel", s => s.Bulbs++, "Another path makes the total resistance smaller, so the cells push a larger current. Each bulb still has the full potential difference.",
                ("The bulbs must now share the same current, so each gets less.", "That would dim bulb 1, and it did not get dimmer. The cells push more current when there is another path."), ("One more bulb always gives more resistance.", "That is true in series. In parallel, one more bulb is one more path, so the total resistance is smaller.")),
            C("Take out bulb 2", "bulb 2 taken out", s => { s.Bulbs--; s.Gone = true; }, "Bulb 1 has its own complete path. The path through bulb 2 is gone, so the cells push a smaller current.",
                ("Bulb 1 gets the current that bulb 2 had.", "That would make bulb 1 brighter. Look: it stayed the same."), ("A gap in one path stops the current everywhere.", "That is true in series. In parallel, each bulb has its own path.")),
            C("Add one more cell in series", "one more cell in series", s => s.Cells++, "One more cell gives a larger potential difference across every path, so the current is larger.",
                ("One more cell gives the current one more path.", "The cells are in series with each other. The paths did not change."), ("One more cell makes the resistance smaller.", "The resistance is in the bulbs, and they did not change.")),
            C("Open the main switch", "the switch is open", s => s.Closed = false, "The main switch is in the path of both bulbs, so the gap stops all the current.",
                ("Each bulb has its own path, so the bulbs stay on.", "The main switch is in the part that both paths share."), ("An open switch lets the current through.", "An open switch leaves a gap in the path.")),
        };

        State before = new State(); bool made; Change[] Now => network.Index == 0 ? Series : Parallel; public Change Chosen => Now[change.Index];
        LabChoice network, change; readonly LabChoice[] guess = new LabChoice[4]; Ns9Steps why; int right;

        public override string Id => "ns9-circuit-predictor";
        public override string Title => "Circuit predictor: change it, predict it, see it";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Predict what happens to the meters and the bulbs when one thing in a circuit changes. Then make the change, see if you were right, and give the cause.";
        public override string[] Method => new[]
        {
            "Choose a series or a parallel circuit, and one change.",
            "Look at the circuit as it is now. Predict what each meter and bulb 1 will do.",
            "Make the change and watch. Compare it with your predictions.",
            "Choose the cause. Then try another change. Do at least one in series and one in parallel."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The one thing that you change"), ("Dependent", "The meter readings and the brightness of bulb 1"), ("Controlled", "Everything else: the same kind of cells, bulbs and wires") };
        public override string[] Safety => new[] { "Use only cells for circuits that you build. Never use the electricity from a wall socket.", "Don't connect the two ends of a cell with a wire alone. The wire gets very hot." };
        public override string Model => "Each cell gives 1,5 V and all the bulbs are the same. The bulbs keep the same resistance, so the numbers stay simple; real bulbs have more resistance when they are hot. " + DotsShow;

        public string ThirdName => network.Index == 0 ? "V₂, across bulb 1" : "A₂, next to bulb 1";
        public State Before => before; public State After { get { var s = before.Copy(); Chosen.Do(s); return s; } }
        /// <summary>The right prediction, as a place in Trends, for A₁, V₁, the third meter and the brightness.</summary>
        public int[] Answers()
        {
            var b = before; var a = After; int T(double x, double y) => y < 1e-9 ? 4 : Math.Abs(x - y) < 1e-9 ? 3 : y > x ? 1 : 2;
            return new[] { T(b.Main, a.Main), T(b.Volts, a.Volts), T(b.Third, a.Third), T(b.Bright, a.Bright) };
        }

        protected override void Build()
        {
            Scene.Look(0, 0.55, 0.15, 11.6, 0, 34);
            PutOut();

            network = Choice("network", "Circuit", new[] { "Bulbs in series", "Bulbs in parallel" }, () => { change.Index = 0; change.Options = Now.Select(c => c.Name).ToArray(); guess[2].Label = ThirdName; Fresh(); });
            change = Choice("change", "The change", Series.Select(c => c.Name).ToArray(), Fresh);
            string[] asks = { "A₁, the ammeter", "V₁, across the cells", ThirdName, "Brightness of bulb 1" };
            for (int i = 0; i < 4; i++) { guess[i] = Choice("guess" + i, asks[i], Trends); guess[i].Visible = () => !made; }
            Button("make", "Make the change and see", Make, true).Visible = () => !made;
            why = new Ns9Steps(this, Random, "The cause", "Check the cause") { Open = () => made }; why.End = Finish;
            Button("again", "Put it back and try another change", Fresh, true).Visible = () => made && why.Finished;
            Read("A₁", () => Fix(now.Main, 2) + " A"); Read("V₁", () => Fix(now.Volts, 1) + " V"); Read("V₂ or A₂", () => network.Index == 0 ? Fix(now.Third, 1) + " V" : Fix(now.Third, 2) + " A");
            Read("Bulb 1", () => Light(now));
            Table.Columns = new[] { new Column("Circuit"), new Column("Change"), new Column("Right predictions of 4", "", 0) }; Table.Needed = 2; Table.MaxRows = 12;
            Fresh(); Ask();
        }

        void Fresh()
        {
            before = new State { Parallel = network.Index == 1 }; now = before.Copy(); made = false; foreach (var g in guess) g.Index = 0;
            why.Begin(new[] { Ns9Steps.Move("Why? Choose the cause.", "", Chosen.Right, Chosen.Wrong) }); Connect(now, true); ReadNow();
            Message = "Next: " + char.ToLower(Chosen.Name[0]) + Chosen.Name.Substring(1) + ". Predict first. Then make the change.";
        }

        void Make()
        {
            if (made) return;
            if (guess.Any(g => g.Index == 0)) { Message = "Make all four predictions first. A guess is fine: you will see the answer soon."; return; }
            var answers = Answers(); right = guess.Select((g, i) => g.Index == answers[i] ? 1 : 0).Sum(); made = true; now = After; Connect(now, true); ReadNow();
            string[] what = { "A₁", "V₁", network.Index == 0 ? "V₂" : "A₂", "Bulb 1" }; string[] did = { "increases", "decreases", "stays the same", "becomes zero" };
            var wrong = Enumerable.Range(0, 4).Where(i => guess[i].Index != answers[i]).Select(i => $"{what[i]} {(i == 3 ? new[] { "gets brighter", "gets dimmer", "stays the same", "goes off" }[answers[i] - 1] : did[answers[i] - 1])}").ToArray();
            Message = (right == 4 ? "All 4 predictions are right." : $"{right} of 4 right. {string.Join(", ", wrong)}.") + " " + why.Now.Ask;
        }

        string Finish()
        {
            if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { network.Index == 0 ? "Series" : "Parallel", Chosen.Name, right });
            return Chosen.Right;
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 1.35 : 0.85, 0.15, phone ? 12.2 : 11.6, 0, phone ? 40 : 34);
            Run(dt);
        }

        protected override Cell[] Measure() { Message = "Each change is recorded by itself, after you choose its cause."; return null; }

        void Ask()
        {
            Questions.Add(Ns9Ask.Pick("Current in a series circuit", 2, "Two bulbs are connected in series. Ammeter A₁ is before the bulbs and ammeter A₂ is after them. A₁ reads 0,4 A. What does A₂ read, and why?",
                "The current is the same at every point of a series circuit. The bulbs change energy. They don't use up current.",
                "0,4 A, because the current is the same everywhere in a series circuit",
                ("Less than 0,4 A, because the bulbs use up some of the current", "current-used-up", "Move the ammeter past the bulbs in the lab. Does its reading change?"),
                ("0 A, because the bulbs use all the current", "current-used-up", "If no current came back to the cells, the circuit would not work."),
                ("0,8 A, because there are two bulbs", "add-current", "The two bulbs are in one path. Nothing is added to the current.")));
            Questions.Add(Ns9Ask.Table("One more bulb", 4, "One more identical bulb is added to each circuit. Complete the table.", "In series: more resistance, less current, dimmer bulbs. In parallel: one more path, less total resistance, more current from the cells, and each bulb stays as bright.",
                new[] { "", "Bulbs in series", "Bulbs in parallel" }, new[] { "Current from the cells | [0] | [1]", "Brightness of each bulb | [2] | [3]" },
                Ns9Ask.Trend("In series, one more bulb gives more resistance.", 1, "increases", "decreases", "stays the same"), Ns9Ask.Trend("In parallel, one more bulb is one more path.", 0, "increases", "decreases", "stays the same"),
                Ns9Ask.Trend("In series, the bulbs share the potential difference of the cells.", 1, "brighter", "dimmer", "the same"), Ns9Ask.Trend("In parallel, each bulb has the full potential difference.", 2, "brighter", "dimmer", "the same")));
            int n = Random.Next(2, 5); double each = 0.1 * Random.Next(2, 6), total = Math.Round(n * each, 2);
            Questions.Add(Ns9Ask.Number("Current splits in parallel", 2, $"{n} identical bulbs are connected in parallel. The ammeter next to the cells reads {Num(total)} A. Calculate the current through one bulb.", each, "A",
                new[] { "The current splits equally, because the bulbs are identical.", $"{Num(total)} ÷ {n} = {Num(each)} A" }, (total, "same-current", "That is the current from the cells. It splits between the paths."), (total * n, "multiplied", "The current splits, so each path gets less.")));
            int m = Random.Next(2, 5); double v = 1.5 * m * Random.Next(1, 3);
            Questions.Add(Ns9Ask.Number("Potential difference in series", 2, $"{m} identical bulbs are connected in series to cells with a potential difference of {Num(v)} V. Calculate the reading on a voltmeter across one bulb.", v / m, "V",
                new[] { "The bulbs share the potential difference equally, because they are identical.", $"{Num(v)} ÷ {m} = {Num(v / m)} V" }, (v, "same-volts", "That is true for bulbs in parallel. In series the bulbs share it."), (v * m, "multiplied", "The bulbs share the potential difference, so each gets less.")));
            Questions.Add(Ns9Ask.Pick("Lights in a house", 2, "One light in a house burns out and the other lights stay on. What does this show, and why?",
                "Each light is in its own path. A gap in one path doesn't stop the current in the others.",
                "The lights are in parallel: each one has its own path",
                ("The lights are in series: the current jumps over the broken one", "jumps-gap", "A current can't jump over a gap in a series circuit."),
                ("The lights are in series: the switch of the broken one is closed", "switch-words", "In series, one broken light puts all of them off."),
                ("The lights are in parallel: the others get the extra current and become brighter", "extra-current", "Take out bulb 2 in the parallel circuit. Did bulb 1 become brighter?")));
            Questions.Add(Ns9Ask.Pick("Open and closed switches", 1, "The switch in a circuit is open. What does this mean?", "Open means that there is a gap in the path, like a drawbridge that is up. The current stops.",
                "There is a gap, so there is no current", ("The current can go through it, like an open door", "switch-words", "An open door lets people through, but an open switch has a gap in the metal."), ("The cells are flat", "cells-flat", "The switch tells you nothing about the cells.")));
        }
    }
}
