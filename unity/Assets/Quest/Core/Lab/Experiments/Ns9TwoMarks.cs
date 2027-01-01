using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9 revision: the two-mark explanation and the term. Since November 2026 half of the national exam is written: terms, and
    /// explanations with one mark for the cause and one for the effect (see docs/natural-sciences-grade-9-plan.md). In TIMSS 2019 only
    /// 15 % of written answers were fully right. The learner builds each answer in two halves and sees it as a full sentence.
    /// </summary>
    public abstract class Ns9TwoMarks : Experiment, IGrade9
    {
        /// <summary>A question, its cause and its effect, each with two wrong ones and their help, and the whole answer.</summary>
        public class Why { public string Ask, Cause, Effect, Full; public (string, string)[] NoCause, NoEffect; }
        public class Term { public string Word, Meaning; public string[] Near; }
        protected static Why W(string ask, string cause, string effect, string full, (string, string) c1, (string, string) c2, (string, string) e1, (string, string) e2) => new Why { Ask = ask, Cause = cause, Effect = effect, Full = full, NoCause = new[] { c1, c2 }, NoEffect = new[] { e1, e2 } };
        protected static Term T(string word, string meaning, params string[] near) => new Term { Word = word, Meaning = meaning, Near = near };
        public abstract Why[] Whys { get; } public abstract Term[] Terms { get; }

        LabChoice mode; Ns9Steps steps; AtpForcesBoard board; Sign ask, cause, effect, full, head, tally; Shape barC, barE; int at, terms, whys; int[] order, words; int place, wordAt; string[] five = new string[0]; string[] meanings = new string[0];

        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Write full answers: name the term for a description, and explain a why question with one cause and one effect.";
        public override string[] Method => new[] { "Explain why: read the question and choose the cause. That is the first mark.", "Then choose the effect. That is the second mark. Read the whole sentence aloud.", "Name the term: read the description and choose the word. Five in a row make a set.", "Cover the screen and write one answer from memory." };
        public override string Model => "The sentences are examples. In the exam, other words are fine if the cause and the effect are both there.";
        public Ns9Steps Steps => steps; public int WhysDone => whys; public int TermsDone => terms;

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 11.6, 7.6, 0.07); head = board.Words("", 0, 3.3, 0.3, "475569"); ask = board.Words("", 0, 2.35, 0.42, "7C2D12");
            barC = Scene.Shape("FDE68A", 1, true).Panel(10.6, 1.05); barC.At = board.At(0, 0.85, 0.02); barE = Scene.Shape("BBF7D0", 1, true).Panel(10.6, 1.05); barE.At = board.At(0, -0.45, 0.02); cause = board.Words("", 0, 0.85, 0.3); effect = board.Words("", 0, -0.45, 0.3); full = board.Words("", 0, -2.1, 0.34, "166534"); tally = board.Words("", 0, -3.35, 0.26, "475569");
            order = Enumerable.Range(0, Whys.Length).OrderBy(_ => Random.Next()).ToArray(); words = Enumerable.Range(0, Terms.Length).OrderBy(_ => Random.Next()).ToArray();
            mode = Choice("mode", "What to practise", new[] { "Explain why", "Name the term" }, Open);
            steps = new Ns9Steps(this, Random) { End = Ended }; Button("next", "", Next, true).Text = () => mode.Index == 0 ? "Next question" : "Five more terms"; Controls.Last().Visible = () => steps.Finished; Open(); Ask();
        }
        string Ended() { if (mode.Index == 0) { whys++; return "Both marks. Read the whole sentence on the board."; } terms += 5; return "Five terms done. " + steps.Went; }
        void Next() { if (mode.Index == 0) place = (place + 1) % order.Length; else wordAt = (wordAt + 5) % words.Length; Open(); }

        void Open()
        {
            if (mode.Index == 0)
            {
                at = order[place]; var w = Whys[at]; steps.Begin(new[] { Ns9Steps.Move("What is the cause?", "that is the cause: 1 mark", w.Cause, w.NoCause), Ns9Steps.Move("What is the effect?", "that is the effect: 1 mark", w.Effect, w.NoEffect) }, w.Ask); return;
            }
            var set = Enumerable.Range(0, 5).Select(i => Terms[words[(wordAt + i) % words.Length]]).ToArray(); five = set.Select(x => x.Word).ToArray(); meanings = set.Select(x => x.Meaning).ToArray();
            steps.Begin(set.Select(x => Ns9Steps.Move(x.Meaning + ". What is the word?", Ns9Draw.Low(x.Word), x.Word, x.Near.Select(n => (n, Help(n, x))).ToArray())));
        }
        /// <summary>What the wrong word means, if the list has it.</summary>
        string Help(string word, Term right) { var t = Terms.FirstOrDefault(x => x.Word == word); return t != null ? $"{word}: {Ns9Draw.Low(t.Meaning)}. That is not this one." : $"{word} is another word from this work. Read the description again, and look for its key word."; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 19.5 : 18, 0, 3); int d = steps.Done; bool why = mode.Index == 0; barC.Visible = barE.Visible = cause.Visible = effect.Visible = why;
            if (why) { var w = Whys[at]; head.Text = "Explain (2 marks)"; ask.Text = Ns9Steps.Wrap(w.Ask, 44); cause.Text = d > 0 ? Ns9Steps.Wrap(w.Cause, 62) : "Cause: ?"; effect.Text = d > 1 ? Ns9Steps.Wrap(w.Effect, 62) : "Effect: ?"; full.Text = d > 1 ? Ns9Steps.Wrap(w.Full, 54) : ""; full.At = board.At(0, -2.1, 0.05); tally.Text = whys > 0 ? $"Explanations done: {whys}" : ""; }
            else { head.Text = "Name the term (1 mark)"; ask.Text = steps.Finished ? "Five terms done" : Ns9Steps.Wrap(meanings[d], 44); full.Text = string.Join("\n", five.Take(d)); full.At = board.At(0, -0.6, 0.05); tally.Text = terms > 0 ? $"Terms done: {terms}" : ""; }
        }

        void Ask()
        {
            foreach (int i in order.Skip(order.Length - 3))
            {
                var w = Whys[i]; string Join(string c, string e) => c + ". " + e + ".";
                Questions.Add(Ns9Ask.Pick("Cause and effect", 2, w.Ask + " Choose the answer that earns both marks.", w.Full, Join(w.Cause, w.Effect), (Join(w.Cause, w.NoEffect[0].Item1), "wrong-effect", "The first sentence is right. " + w.NoEffect[0].Item2), (Join(w.NoCause[0].Item1, w.Effect), "wrong-cause", "The second sentence is right. " + w.NoCause[0].Item2)));
            }
            var four = words.Skip(words.Length - 4).Select(i => Terms[i]).ToArray();
            Questions.Add(Ns9Ask.Table("Terms", 4, "Give the word for each description.", string.Join(", ", four.Select(x => x.Word)) + ".", new[] { "Description", "Term" }, four.Select((x, i) => $"{x.Meaning} | [{i}]").ToArray(), four.Select(x => Ns9Ask.Gap("Look for the key word in the description.", new[] { x.Word }.Concat(x.Near).ToArray())).ToArray()));
        }
    }

    /// <summary>Terms 3 and 4, which the national exam asks.</summary>
    public class Ns9TwoMarksEnergyEarth : Ns9TwoMarks
    {
        public override string Id => "ns9-two-marks-energy-earth"; public override string Title => "Say it for two marks: Energy and Earth"; public override string Topic => "Revision of Energy and Earth"; public override string Subject => "Energy";
        public static readonly Why[] AllWhys =
        {
            W("Why do two bulbs in series get dimmer when a third one is added?", "The third bulb adds resistance to the only path", "So the current gets smaller, and each bulb gives less light", "The third bulb adds resistance, so the current is smaller and each bulb is dimmer.", ("The third bulb uses up the current first", "Bulbs don't use up current. It is the same everywhere in series."), ("The cells become flat at once", "The cells are the same as before. What did the new bulb add?"), ("So the current gets larger, and each bulb gives more light", "More resistance makes the current smaller."), ("So the cells get a higher voltage", "The cells stay the same.")),
            W("Why does a lamp at home stay on when another one burns out?", "The lamps are connected in parallel, each in its own path", "So a gap in one path does not stop the current in the others", "The lamps are in parallel, so a gap in one path does not stop the current in the others.", ("The lamps are connected in series, one after the other", "In series, one gap stops everything."), ("The lamps have their own cells", "They all use the mains. How are they connected?"), ("So the broken lamp passes its current on", "No current goes through a gap."), ("So the current jumps over the gap", "A current can't jump over a gap in a lamp.")),
            W("Why does an astronaut weigh less on the Moon than on Earth?", "The gravity of the Moon is weaker", "So it pulls the same mass with a smaller force", "The Moon's gravity is weaker, so it pulls the same mass with a smaller force.", ("There is no gravity on the Moon", "There is gravity: astronauts came down again when they jumped."), ("The astronaut loses mass", "The mass stays the same everywhere."), ("So the astronaut has less matter", "The amount of matter stays the same. What is smaller?"), ("So the astronaut floats away", "The Moon still pulls.")),
            W("Why does a rubbed plastic ruler attract small pieces of paper?", "Rubbing moves electrons to the ruler, so it becomes negative", "It pushes electrons in the paper away, and the positive side of the paper is attracted", "Electrons move to the ruler and make it negative. It pushes electrons in the paper away, and the positive side that is left is attracted.", ("Rubbing makes the ruler magnetic", "Plastic can't become a magnet. Think of charges."), ("Rubbing moves protons to the ruler", "Protons stay in the atoms. Only electrons move."), ("The paper gets warm and rises", "The paper moves towards the ruler. Which force does that?"), ("The paper becomes negative and is attracted", "Two negative things repel.")),
            W("Why is electricity sent along power lines at a very high voltage?", "At a high voltage the current in the lines is smaller", "So less energy is lost as heat on the way", "A high voltage needs a smaller current, so less energy is lost as heat in the lines.", ("At a high voltage the lines are shorter", "The distance stays the same. What happens to the current?"), ("At a high voltage the current is larger", "For the same power, a higher voltage means a smaller current."), ("So the homes get a higher voltage", "A transformer lowers it again for the homes."), ("So the electricity travels faster", "It arrives almost at once in any case. What is saved?")),
            W("Why does a metal kettle need an earth wire?", "If the live wire touches the metal, the metal becomes live", "The earth wire leads the current to the ground, so nobody gets a shock", "If the metal becomes live, the earth wire leads the current to the ground, so nobody gets a shock.", ("The kettle can't boil water without it", "A kettle boils with the live and the neutral wire. What if something breaks?"), ("The metal gets hot", "All kettles get hot. What is the danger with electricity?"), ("The earth wire warms the water faster", "There is normally no current in the earth wire."), ("The earth wire makes the bill smaller", "It is there for safety.")),
            W("Why is iron ore crushed before the iron is taken out?", "The mineral grains are locked up in the waste rock", "Crushing sets them free, so that they can be separated", "The mineral grains are locked up in the rock. Crushing sets them free, so that they can be separated.", ("The ore is too heavy to carry", "Crushing doesn't change the mass."), ("The ore must cool down", "Ore is not hot. What is inside the rock?"), ("Crushing changes the mineral into metal", "That happens in the furnace."), ("Crushing makes the ore magnetic", "The mineral was magnetic before.")),
            W("Why are fossils found in sedimentary rock?", "Mud and sand cover dead animals and plants", "The layers are pressed into rock with the remains inside", "Mud and sand cover the dead animals, and the layers are pressed into rock with the remains inside.", ("Lava covers dead animals", "Lava would burn them."), ("Animals dig into the rock to sleep", "The rock forms after the animal has died."), ("The heat changes the remains into metal", "There is little heat here. Think of layers."), ("The remains melt and become magma", "Then nothing would be left to find.")),
            W("Why does the temperature rise with height in the stratosphere?", "There is ozone in the stratosphere", "The ozone takes in ultraviolet rays from the Sun and warms the air", "The ozone in the stratosphere takes in ultraviolet rays from the Sun, and that warms the air.", ("The stratosphere is close to the ground", "The layer below is closer to the ground."), ("There are many clouds in the stratosphere", "Clouds are in the troposphere."), ("The ozone burns like a fire", "Ozone takes in rays. It doesn't burn."), ("The ozone lets all the rays go through", "Then they would not warm the air.")),
            W("Why does more carbon dioxide make the Earth warmer?", "Carbon dioxide takes in heat that the ground gives off", "It sends part of the heat back, so less of it escapes into space", "Carbon dioxide takes in heat from the ground and sends part of it back, so less heat escapes into space.", ("Carbon dioxide makes a hole in the ozone layer", "That is another problem, with other gases."), ("Carbon dioxide gives off its own heat, like a fire", "The gas makes no heat. Where does the heat come from?"), ("It stops the sunlight, so the Earth cools", "Light goes through. And the question says warmer."), ("It makes the Sun shine more strongly", "The Sun doesn't change.")),
            W("Why does cutting down a forest harm a river?", "There are no more roots to hold the soil", "Rain washes the soil into the river, and the water becomes muddy", "Without roots to hold it, the soil is washed into the river by the rain, and the water becomes muddy.", ("There are no more leaves to drink the river", "Think of what roots do for the soil."), ("The fish move into the trees", "Fish live in water. What held the soil?"), ("The river flows up the hill", "Water always flows down. What does it carry?"), ("The water becomes cleaner", "The question says that it harms the river.")),
            W("Why will the Sun never become a black hole?", "The mass of the Sun is too small", "So its gravity is too weak to press it together so far", "The Sun's mass is too small, so its gravity is too weak to press it together that far.", ("The Sun is too hot", "Stars that become black holes are even hotter."), ("The Sun is too far away", "The distance to us makes no difference."), ("So it will shine for ever", "The Sun will end as a white dwarf."), ("So it will become a planet", "A star doesn't become a planet.")),
        };
        public static readonly Term[] AllTerms =
        {
            T("Resistor", "A part of a circuit that opposes the current", "Cell", "Switch"), T("Electrolyte", "The liquid in a cell that conducts a current", "Electrode", "Insulator"), T("Ammeter", "The instrument that measures current", "Voltmeter", "Resistor"), T("Voltmeter", "The instrument that measures potential difference", "Ammeter", "Cell"),
            T("Weight", "The force of gravity on an object, in newtons", "Mass", "Friction"), T("Mass", "The amount of matter in an object, in kilograms", "Weight", "Volume"), T("Friction", "The force between two surfaces that rub against each other", "Tension", "Gravity"), T("Turbine", "A wheel with blades that steam, water or wind turns", "Generator", "Transformer"),
            T("Generator", "A machine that changes movement into electrical energy", "Turbine", "Transformer"), T("Transformer", "A device that raises or lowers the voltage", "Generator", "Fuse"), T("Fuse", "A thin wire that melts when the current is too large", "Switch", "Transformer"), T("Kilowatt-hour", "The unit in which electrical energy is sold", "Kilowatt", "Volt"),
            T("Weathering", "The breaking up of rock into smaller pieces", "Erosion", "Deposition"), T("Erosion", "The carrying away of pieces of rock and soil", "Weathering", "Deposition"), T("Deposition", "The settling of sediment in a new place", "Erosion", "Weathering"), T("Ore", "Rock with enough of a useful mineral to mine it", "Mineral", "Sediment"),
            T("Troposphere", "The layer of the atmosphere where the weather happens", "Stratosphere", "Lithosphere"), T("Stratosphere", "The layer of the atmosphere with the ozone layer in it", "Troposphere", "Thermosphere"), T("Biosphere", "All the living things on Earth", "Hydrosphere", "Lithosphere"), T("Nebula", "A cloud of gas and dust in which stars are born", "Supernova", "Galaxy"),
        };
        public override Why[] Whys => AllWhys; public override Term[] Terms => AllTerms;
    }
}
