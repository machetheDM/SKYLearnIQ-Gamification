using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, energy transfer in electrical systems: drawing a circuit diagram from words. Circuits with their symbols are about 12 %
    /// of the marks of the November papers of 2022 to 2025, and 43 % of those marks are for drawing (see docs/natural-sciences-grade-8-plan.md).
    /// The papers describe a circuit, such as two cells in series, two bulbs in parallel and an open switch, and give one mark for
    /// each part. Here the learner puts a symbol in each place, and the memo marks the same way. A right diagram then works: the
    /// charges move and the bulbs glow, if the path is complete.
    /// </summary>
    public class CircuitSymbols : Experiment, IGrade8
    {
        public const int Gap = 0, Wire = 1, Cell1 = 2, Cell2 = 3, Cell3 = 4, Open = 5, Closed = 6, Bulb = 7, Resistor = 8, Ammeter = 9, Fuse = 10;
        public static readonly string[] Names = { "Nothing", "Wire", "One cell", "Two cells", "Three cells", "Open switch", "Closed switch", "Bulb", "Resistor", "Ammeter", "Fuse" };
        public static readonly string[] Places = { "Left side", "Top, first place", "Top, second place", "First branch", "Second branch" };
        static readonly string[] Words = { "", "", "one cell", "two cells in series", "three cells in series", "an open switch", "a closed switch", "a bulb", "a resistor", "an ammeter", "a fuse" };

        /// <summary>What the words ask for: the cells, the parts on the one path, and the parts in the two branches.</summary>
        public class Circuit
        {
            public int Cells; public int[] Main = new int[0], Branches = new int[0];
            public int Marks => 1 + Main.Length + (Branches.Length > 0 ? 1 : 0);
            public bool Flows => !Main.Contains(Open);
            public string Say
            {
                get
                {
                    var parts = new List<string> { Words[Cells] }; var left = Main.ToList(); int bulbs = left.Count(x => x == Bulb);
                    if (bulbs > 1) { left.RemoveAll(x => x == Bulb); parts.Add((bulbs == 2 ? "two" : "three") + " bulbs in series"); }
                    parts.AddRange(left.Select(x => Words[x]));
                    if (Branches.Length > 0) parts.Add(Branches.All(x => x == Bulb) ? "two bulbs in parallel" : "a bulb and a resistor in parallel with each other");
                    return char.ToUpper(parts[0][0]) + parts[0].Substring(1) + ", " + string.Join(", ", parts.Skip(1).Take(parts.Count - 2)) + (parts.Count > 2 ? " and " : "") + parts[parts.Count - 1] + ".";
                }
            }
        }

        Circuit now; readonly int[] drawn = new int[5]; int tries, drawnRight, round; bool done, shown; double phase;
        AtpForcesBoard board; Sign[] task; Sign mark; LabChoice place, symbol;
        readonly Shape[] ink = new Shape[5], glow = new Shape[5]; readonly Sign[] letters = new Sign[5]; Shape rails, ends, pad;

        public override string Id => "circuit-symbols";
        public override string Title => "Draw the circuit: from words to symbols";
        public override string Topic => "Energy transfer in electrical systems";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Draw circuit diagrams with the right symbols, from a description in words. Then see if the circuit works.";
        public override string[] Method => new[]
        {
            "Read on the board which parts the circuit must have.",
            "Choose a place in the diagram and a symbol, and put it there.",
            "Use a wire in each place that has no part. Leave the second branch empty when everything is on one path.",
            "Check your diagram. Each right part earns a mark, as in the exam.",
            "Watch the circuit work, then draw the next one."
        };
        public override (string, string)[] Variables => new[] { ("You choose", "The symbol in each place"), ("You see", "Whether the bulbs glow"), ("Stays the same", "The shape of the diagram") };
        public override string[] Safety => new[] { "Use cells for circuits in class. Never work with the mains supply of a house.", "A wire straight across a cell makes a short circuit. The cell and the wire get very hot." };
        public override string Model => "The yellow dots show the direction of the current, from the positive terminal to the negative terminal. Real charges are far too small to see.";

        public Circuit Now => now; public bool Done => done; public IReadOnlyList<int> Drawn => drawn;

        // the middle of each place, and whether it lies flat
        static readonly (double x, double y, bool flat)[] At = { (-5.2, -0.75, false), (-3.2, 1.45, true), (-0.5, 1.45, true), (1.6, -0.75, false), (4.8, -0.75, false) };
        const double Top = 1.45, Low = -2.95, Half = 0.85;

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            task = new[] { board.Words("", 0, 3.3, 0.34), board.Words("", 0, 2.75, 0.34) };
            mark = board.Words("", 0, -3.45, 0.32, "047857");
            pad = pen.New("DBEAFE", 0.012); pad.Panel(2.3, 2.3);
            rails = pen.New("334155", 0.02);
            Draw(rails, new[]
            {
                Seg(At[0].x, Low, At[0].x, At[0].y - Half), Seg(At[0].x, At[0].y + Half, At[0].x, Top), Seg(At[0].x, Top, At[1].x - Half, Top), Seg(At[1].x + Half, Top, At[2].x - Half, Top),
                Seg(At[2].x + Half, Top, At[3].x, Top), Seg(At[3].x, Top, At[3].x, At[3].y + Half), Seg(At[3].x, At[3].y - Half, At[3].x, Low), Seg(At[0].x, Low, At[3].x, Low)
            });
            ends = pen.New("334155", 0.02);
            Draw(ends, new[] { Seg(At[3].x, Top, At[4].x, Top), Seg(At[4].x, Top, At[4].x, At[4].y + Half), Seg(At[4].x, At[4].y - Half, At[4].x, Low), Seg(At[3].x, Low, At[4].x, Low) });
            for (int i = 0; i < 5; i++)
            {
                glow[i] = pen.Disc("FDE047", 0.4, At[i].x, At[i].y, 0.022); ink[i] = pen.New("0F172A", 0.04); ink[i].At = board.At(At[i].x, At[i].y, 0.04);
                letters[i] = board.Words("", At[i].x, At[i].y, 0.42);
            }
            place = Choice("place", "Place in the diagram", Places);
            symbol = Choice("symbol", "Symbol", Names.Skip(1).Append("Nothing").ToArray());
            Button("put", "Put it there", Put, true).Visible = () => !done;
            Button("check", "Check my diagram", Check).Visible = () => !done;
            Button("show", "Show me", Show).Visible = () => !done && tries >= 2;
            Button("new", "Next circuit", New, true).Visible = () => done;
            place.Visible = symbol.Visible = () => !done;
            Read("Right at the first check", () => $"{drawnRight} of {round}");
            New(); Ask();
        }

        /// <summary>A new description. Circuits on one path and circuits with two branches take turns.</summary>
        public void New()
        {
            var c = new Circuit { Cells = Cell1 + Random.Next(3) }; int state = Random.Next(3) == 0 ? Open : Closed;
            if (round % 2 == 0)
            {
                var sets = new[] { new[] { state, Bulb, Bulb }, new[] { state, Bulb, Resistor }, new[] { Ammeter, Bulb, Bulb }, new[] { Fuse, state, Bulb }, new[] { Ammeter, state, Bulb } };
                c.Main = sets[Random.Next(sets.Length)];
            }
            else
            {
                var sets = new[] { new[] { state }, new[] { state, Ammeter }, new[] { state, Resistor }, new[] { state, Fuse } };
                c.Main = sets[Random.Next(sets.Length)]; c.Branches = Random.Next(4) == 0 ? new[] { Bulb, Resistor } : new[] { Bulb, Bulb };
            }
            now = c; round++; tries = 0; done = shown = false; for (int i = 0; i < 5; i++) Set(i, Gap);
            place.Index = 0; symbol.Index = Cell1 - 1;
            var say = Split(c.Say); task[0].Text = say.a; task[1].Text = say.b;
            Message = "Draw this circuit: " + c.Say;
        }

        /// <summary>Breaks a long description into two lines at a comma or a space near the middle.</summary>
        static (string a, string b) Split(string s)
        {
            if (s.Length < 46) return (s, ""); int mid = s.Length / 2;
            int cut = Enumerable.Range(0, s.Length).Where(i => s[i] == ' ').OrderBy(i => Math.Abs(i - mid) - (s[i - 1] == ',' ? 8 : 0)).First();
            return (s.Substring(0, cut), s.Substring(cut + 1));
        }

        static bool IsCells(int s) => s >= Cell1 && s <= Cell3;
        void Put()
        {
            int s = symbol.Index == Names.Length - 1 ? Gap : symbol.Index + 1, p = place.Index;
            if (IsCells(s) && p != 0) { Message = "In this diagram the cells go on the left side."; return; }
            if (!IsCells(s) && s != Gap && p == 0) { Message = "The left side is for the cells."; return; }
            Set(p, s); int empty = drawn.Count(x => x == Gap);
            Message = s == Gap ? $"{Places[p]} is empty now." : $"{Names[s]}: {Places[p].ToLowerInvariant()}." + (empty > 1 ? " Fill the next place." : empty == 1 && drawn[4] == Gap ? " Is everything on one path? Then check it." : "");
            if (s != Gap && p < 4) place.Index = p + 1;
        }

        void Set(int p, int s)
        {
            drawn[p] = s; letters[p].Text = s == Ammeter ? "A" : s == Gap ? "?" : ""; letters[p].Colour = s == Gap ? "94A3B8" : "0F172A";
            Draw(ink[p], Symbol(s).Select(l => At[p].flat ? l : (Up(l.Item1), Up(l.Item2))));
        }
        /// <summary>Turns a flat symbol so that its right-hand end is on top.</summary>
        static V3 Up(V3 v) => new V3(-v.Y, v.X, 0);

        /// <summary>A symbol that lies flat, from −0,85 to 0,85. A cell's long line is its positive terminal, on the right.</summary>
        static IEnumerable<(V3, V3)> Symbol(int s)
        {
            if (s == Gap) yield break;
            if (s == Wire) { yield return Seg(-Half, 0, Half, 0); yield break; }
            if (IsCells(s))
            {
                int n = s - Cell1 + 1; double x = -0.2 * n + 0.02; yield return Seg(-Half, 0, x, 0);
                for (int k = 0; k < n; k++)
                {
                    foreach (double d in new[] { -0.035, 0.0, 0.035 }) yield return Seg(x + d, -0.2, x + d, 0.2);
                    yield return Seg(x + 0.2, -0.45, x + 0.2, 0.45);
                    if (k < n - 1) { yield return Seg(x + 0.2, 0, x + 0.4, 0); x += 0.4; }
                }
                yield return Seg(x + 0.2, 0, Half, 0); yield break;
            }
            double r = s == Open || s == Closed ? 0.42 : s == Resistor || s == Fuse ? 0.5 : 0.4;
            yield return Seg(-Half, 0, -r, 0); yield return Seg(r, 0, Half, 0);
            if (s == Open || s == Closed)
            {
                foreach (var q in Ring(-r, 0, 0.05, 8).Concat(Ring(r, 0, 0.05, 8))) yield return q;
                yield return s == Open ? Seg(-r, 0, 0.3, 0.45) : Seg(-r, 0, r, 0);
            }
            else if (s == Resistor || s == Fuse) { foreach (var q in Box(-r, -0.19, r, 0.19)) yield return q; if (s == Fuse) yield return Seg(-r, 0, r, 0); }
            else
            {
                foreach (var q in Ring(0, 0, r)) yield return q;
                if (s == Bulb) { double d = r * 0.7071; yield return Seg(-d, -d, d, d); yield return Seg(-d, d, d, -d); }
            }
        }

        // ── Marking ──────────────────────────────────────────────────────────────────────

        /// <summary>Marks a diagram as a memo does: the cells, each part, and the two branches. The help is for the first mistake, or "".</summary>
        public (int marks, string help, string code) Mark(IReadOnlyList<int> d)
        {
            bool two = d[3] != Gap && d[4] != Gap; int[] Parts(params int[] at) => at.Select(i => d[i]).Where(x => x != Gap && x != Wire).ToArray();
            var main = (two ? Parts(1, 2) : Parts(1, 2, 3, 4)).ToList(); var branches = two ? Parts(3, 4) : new int[0]; var left = now.Main.ToList(); int marks = 0;
            if (d[0] == now.Cells) marks++;
            foreach (int x in main.ToArray()) if (left.Remove(x)) { marks++; main.Remove(x); }
            bool parallel = now.Branches.Length > 0, same = two && branches.OrderBy(x => x).SequenceEqual(now.Branches.OrderBy(x => x)); if (parallel && same) marks++;
            bool gap = d[0] == Gap || d[1] == Gap || d[2] == Gap || d[3] == Gap && d[4] == Gap;
            if (d[0] == Gap) return (marks, "Every circuit needs a source of energy. Put the cells on the left side.", "no-cells");
            if (d[0] != now.Cells) return (marks, $"Count the cells again: the circuit has {Words[now.Cells]}. One cell is one long line and one short line.", "cell-count");
            if (parallel && !two) return (marks, "In parallel means each part has its own path. Use both branches.", "not-parallel");
            if (two && d.Skip(3).Contains(Wire)) return (marks, "A branch with only a wire is a short circuit: the current would pass the other branch by.", "short-circuit");
            if (!parallel && two) return (marks, "All these parts are in series, on one path. Leave the second branch empty.", "not-series");
            if (left.Contains(Open) && main.Contains(Closed) || left.Contains(Closed) && main.Contains(Open)) return (marks, $"Look at the switch again. The circuit has {(left.Contains(Open) ? "an open switch: its arm is lifted" : "a closed switch: its arm touches both sides")}.", "switch-state");
            if (parallel && !same) return (marks, "Look at the two branches again. Which parts are in parallel?", "wrong-branches");
            if (left.Count > 0) return (marks, $"Something is missing on the path: {Words[left[0]]}.", "part-missing");
            if (main.Count > 0) return (marks, $"The description does not ask for {Words[main[0]]} there. Use a wire.", "extra-part");
            if (gap) return (marks, "There is a gap in the path. Put a wire in each place that has no part.", "gap");
            return (marks, "", "");
        }

        void Check()
        {
            var (marks, help, _) = Mark(drawn); tries++;
            if (help != "") { Message = $"{marks} of {now.Marks} marks. {help}"; return; }
            if (tries == 1) drawnRight++;
            Finish($"{now.Marks} of {now.Marks} marks. ");
        }

        void Show()
        {
            shown = true; Set(0, now.Cells); var main = now.Main.ToList(); while (main.Count < (now.Branches.Length > 0 ? 2 : 3)) main.Add(Wire);
            Set(1, main[0]); Set(2, main[1]); if (now.Branches.Length > 0) { Set(3, now.Branches[0]); Set(4, now.Branches[1]); } else { Set(3, main[2]); Set(4, Gap); }
            Finish("This is one right way to draw it. ");
        }
        void Finish(string start)
        {
            done = true; int bulbs = now.Main.Concat(now.Branches).Count(x => x == Bulb);
            Message = start + (now.Flows ? $"The path is complete, so the {(bulbs == 1 ? "bulb glows" : "bulbs glow")}." : $"The switch is open, so the path is broken and {(bulbs == 1 ? "the bulb does not glow" : "no bulb glows")}.");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3);
            pad.Visible = !done; pad.At = board.At(At[place.Index].x, At[place.Index].y, 0.012);
            bool two = drawn[4] != Gap; ends.Colour = two || !done && place.Index == 4 ? "334155" : "CBD5E1"; ends.Visible = two || !done; letters[4].Visible = two || !done; letters[4].Text = drawn[4] == Ammeter ? "A" : two ? "" : "?";
            bool flows = done && now.Flows;
            for (int i = 0; i < 5; i++) glow[i].Visible = flows && drawn[i] == Bulb;
            mark.Text = done ? (shown ? "One right way to draw it" : $"{now.Marks} of {now.Marks} marks") : "";
            Scene.Dots.Clear(); if (!flows) return;
            phase = (phase + dt * 1.2) % 0.7;
            void Run(params (double x, double y)[] p)
            {
                double s = phase;
                for (int i = 1; i < p.Length; i++)
                {
                    V3 a = board.At(p[i - 1].x, p[i - 1].y, 0.09), b = board.At(p[i].x, p[i].y, 0.09); double l = (b - a).Length;
                    for (; s < l; s += 0.7) Scene.Dots.Add(new Dot { At = V3.Lerp(a, b, s / l), Size = 0.07, Alpha = 1, Colour = "F59E0B", Bright = true });
                    s -= l;
                }
            }
            Run((At[0].x, At[0].y + 0.6), (At[0].x, Top), (At[3].x, Top), (At[3].x, Low), (At[0].x, Low), (At[0].x, At[0].y - 0.6));
            if (two) Run((At[3].x, Top), (At[4].x, Top), (At[4].x, Low), (At[3].x, Low));
        }

        // ── Questions ────────────────────────────────────────────────────────────────────

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "What each part does", Marks = 4, Ask = "Complete the table.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part", "What it does" },
                    Rows = new[] { "Cell | [0]", "Switch | [1]", "Fuse | [2]", "Ammeter | [3]" },
                    All = new[]
                    {
                        new Gap("Gives the circuit its energy", "Opposes the current", "Changes electrical energy into light") { Help = "A cell changes chemical energy into electrical energy." },
                        new Gap("Opens and closes the circuit", "Measures the current", "Stores energy") { Help = "An open switch breaks the path." },
                        new Gap("Melts when the current is too large", "Makes the current larger", "Gives the circuit its energy") { Help = "It protects the circuit." },
                        new Gap("Measures the current", "Opposes the current", "Opens and closes the circuit") { Help = "Its unit is the ampere." }
                    }
                },
                Why = "Learn the symbol, the name and the job of each part together."
            });
            Questions.Add(new Question
            {
                Concept = "The lines of a cell", Marks = 1, Ask = "In the symbol for a cell, what does the longer line show?",
                Options = new[] { "The positive terminal", "The negative terminal", "The switch" }, Why = "The longer line is the positive terminal. The shorter, thicker line is the negative terminal.",
                Slips = { new Slip { Option = 1, Code = "terminals-swapped", Help = "Long line, plus sign: a plus needs more ink." } }
            });
            Questions.Add(new Question
            {
                Concept = "An open switch", Marks = 2, Ask = "Two cells, an open switch and a bulb are in series. Does the bulb glow? Give the reason.",
                Options = new[] { "No, because the path for the current is not complete", "No, because two cells are too weak", "Yes, because the cells always push a current", "Yes, but it is dim" },
                Why = "Current flows only when there is a complete path from one end of the cells to the other.",
                Slips = { new Slip { Option = 1, Code = "blames-cells", Help = "The cells are fine. Look at the switch." }, new Slip { Option = 2, Code = "open-means-on", Help = "An open switch has a gap. Can the current cross a gap?" }, new Slip { Option = 3, Code = "open-means-on", Help = "An open switch has a gap. Can the current cross a gap?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Short circuit", Marks = 2, Ask = "What is a short circuit?",
                Options = new[] { "An easy path with almost no resistance, which the current takes instead of the path through the parts", "A circuit with short wires", "A circuit with only one bulb", "A circuit that has an open switch" },
                Why = "The current takes the path with the least resistance. It becomes very large, and the wires can start a fire.",
                Slips = { new Slip { Option = 1, Code = "short-means-length", Help = "It is about the resistance of the path, not the length of the wires." } }
            });
            Questions.Add(new Question
            {
                Concept = "Series or parallel", Marks = 1, Ask = "A diagram shows two bulbs. Each bulb is in its own branch. How are the bulbs connected?",
                Options = new[] { "In parallel", "In series", "In a short circuit" }, Why = "In parallel, the current has more than one path."
            });
        }
    }
}
