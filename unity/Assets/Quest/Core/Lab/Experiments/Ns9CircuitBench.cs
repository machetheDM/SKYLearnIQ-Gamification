using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What the two Grade 9 circuit activities share: cells, a switch, bulbs and meters on the bench, joined in series or in parallel.</summary>
    public abstract class Ns9CircuitBench : ElectricityBase, IGrade9
    {
        public const double CellVolts = 1.5, BulbOhms = 5;
        public override string Topic => "Series and parallel circuits";
        public override string Subject => "Energy";

        /// <summary>The circuit at one moment.</summary>
        public class State
        {
            public bool Parallel, Closed = true, Past; public int Cells = 2, Bulbs = 2;     // Past: the ammeter is on the other side of the bulbs
            /// <summary>In parallel, a place where a bulb was taken out. Its wires are still there.</summary>
            public bool Gone;
            public double Volts => Cells * CellVolts;
            public double Ohms => Parallel ? BulbOhms / Math.Max(1, Bulbs) : BulbOhms * Bulbs;
            public double Main => Closed && Bulbs > 0 ? Volts / Ohms : 0;
            public double Branch => Parallel ? (Closed ? Volts / BulbOhms : 0) : Main;
            /// <summary>The third meter: across bulb 1 in series, and in the branch of bulb 1 in parallel.</summary>
            public double Third => Parallel ? Branch : Main * BulbOhms;
            public double Bright => Math.Sqrt(Branch * Branch * BulbOhms / 4.05);
            public State Copy() => (State)MemberwiseClone();
        }

        protected State now = new State();
        readonly Prop[] cells = new Prop[3]; readonly Bulb[] bulbs = new Bulb[3]; readonly Sign[] names = new Sign[3]; Prop swich; Dial a1, v1, third; Sign a1Name, v1Name, thirdName;
        readonly Lead[] leads = Enumerable.Range(0, 16).Select(_ => new Lead()).ToArray(); int used; readonly Lead[] drapes = Enumerable.Range(0, 4).Select(_ => new Lead()).ToArray();
        readonly List<(Flow flow, Func<State, double> amps)> flows = new List<(Flow, Func<State, double>)>(); readonly double[] shine = new double[3];

        public static string Light(State s) => s.Bright < 1e-9 ? "off" : "on, " + Num(Math.Round(s.Bright * 10), 0) + " out of 10";

        protected void PutOut()
        {
            for (int i = 0; i < 3; i++) { cells[i] = Scene.Add("Cell", 0, 0, 0, 180); bulbs[i] = AddLamp(0, 0); names[i] = Scene.Label("Bulb " + (i + 1), 0, 0, 0, 0.21); }
            swich = Scene.Add("Switch");
            v1 = Meter("V", -2.9, 2.5, () => now.Volts, 0, 1); a1 = Meter("A", 0, 2.5, () => now.Main, 0); third = Meter("V", 2.9, 2.5, () => now.Third, 0, 1);
            v1Name = Scene.Label("V₁", -2.9, 1.95, 2.5, 0.22); a1Name = Scene.Label("A₁", 0, 1.95, 2.5, 0.22); thirdName = Scene.Label("V₂", 2.9, 1.95, 2.5, 0.22);
            foreach (var l in leads) l.Shape = Scene.Shape("2F7D4F"); foreach (var l in drapes) l.Shape = Scene.Shape(Blue);
        }

        Lead Next(Post a, Post b, params V3[] via) { var l = leads[used++]; l.Shape.Visible = true; return Lay(l, a, b, via); }

        /// <summary>Puts out what the circuit needs. The cells and the switch stand in the middle row, the bulbs in front and the meters at the back.
        /// With three meters there is also V₂ across bulb 1, or A₂ beside it in parallel. Without, one voltmeter stands across the cells or bulb 1.</summary>
        protected void Connect(State s, bool three, bool acrossBulb = false)
        {
            now = s; used = 0; foreach (var l in leads.Concat(drapes)) l.Shape.Visible = false; flows.Clear(); const double row = 0.85, left = -3.5, far = 3.5;
            for (int i = 0; i < 3; i++) { cells[i].Visible = i < s.Cells; cells[i].At = new V3(-2.3 + 1.3 * i, 0, row); }
            swich.At = new V3(2.5, 0, row); bool branchMeter = three && s.Parallel, second = three && !s.Parallel || !three && acrossBulb, first = three || !acrossBulb;
            third.Unit = branchMeter ? "A" : "V"; third.Places = branchMeter ? 2 : 1; third.Prop["Case"].Colour = branchMeter ? null : "2F6FE4";
            third.Prop.Visible = third.Sign.Visible = thirdName.Visible = branchMeter || second; v1.Prop.Visible = v1.Sign.Visible = v1Name.Visible = first;
            thirdName.Text = branchMeter ? "A₂" : three ? "V₂" : "V"; v1Name.Text = three ? "V₁" : "V"; a1Name.Text = three ? "A₁" : "A";
            // The plus ends of the cells point to the left here, so the current leaves at the left.
            V3 P(int i) => cells[i].Anchor("Plus"); V3 M(int i) => cells[i].Anchor("Minus"); var inside = new List<V3>();
            for (int i = s.Cells - 1; i >= 0; i--) { inside.AddRange(Through(cells[i], "Minus", "Plus")); if (i > 0) inside.AddRange(Next(P(i), M(i - 1)).Path); }
            int n = s.Bulbs + (s.Gone ? 1 : 0);
            for (int i = 0; i < 3; i++)
            {
                bool taken = s.Gone && i == n - 1; bulbs[i].Prop.Visible = names[i].Visible = i < n; names[i].Text = $"Bulb {i + 1}" + (taken ? ": taken out" : "");
                bulbs[i].Prop.At = s.Parallel ? new V3(0.1, 0, -0.35 - 0.85 * i) : new V3(((n - 1) / 2.0 - i) * 1.7, 0, -1.3);     // in series, bulb 1 stands on the right, under its voltmeter
                names[i].At = bulbs[i].Prop.At + (s.Parallel ? new V3(taken ? 1.5 : 1.15, 0.35, 0) : new V3(0, 0.1, -0.55)); bulbs[i].Prop["Bulb"].Visible = bulbs[i].Prop["Filament"].Visible = !taken;
            }
            V3 A(int i) => bulbs[i].Prop.Anchor("A"); V3 B(int i) => bulbs[i].Prop.Anchor("B"); int last = n - 1;     // in series the current meets the last bulb first
            var back = Next(swich.Anchor("A"), M(s.Cells - 1)).Path;            // from the switch to the cells
            var toMeter = s.Past ? null : Next(P(0), Pin(a1, "Plus"), new V3(left + 0.35, 0, row), new V3(left + 0.35, 0, 1.55), new V3(-1, 0, 1.75)).Path;
            if (!s.Parallel)
            {
                var path = new List<IEnumerable<V3>> { inside };
                if (s.Past) path.Add(Next(P(0), A(last), new V3(left, 0, row), new V3(left, 0, -1.3)).Path);
                else { path.Add(toMeter); path.Add(ThroughMeter(a1.Prop)); path.Add(Next(Pin(a1, "Minus"), A(last), new V3(1.1, 0, 1.75), new V3(1.1, 0, 1.45), new V3(0.9, 0, 0.12), new V3(-3, 0, -0.1), new V3(left, 0, -0.6), new V3(left, 0, -1.3)).Path); }
                for (int i = last; i >= 0; i--) { path.Add(ThroughLamp(bulbs[i].Prop)); if (i > 0) path.Add(Next(B(i), A(i - 1)).Path); }
                if (s.Past) { path.Add(Next(B(0), Pin(a1, "Plus"), new V3(far + 0.2, 0, -1.3), new V3(far + 0.2, 0, 1.65), new V3(-0.75, 0, 1.65)).Path); path.Add(ThroughMeter(a1.Prop)); path.Add(Next(Pin(a1, "Minus"), swich.Anchor("B"), new V3(1.3, 0, 1.9), new V3(far - 0.1, 0, 1.4)).Path); }
                else path.Add(Next(B(0), swich.Anchor("B"), new V3(far, 0, -1.3), new V3(far, 0, row)).Path);
                path.Add(Through(swich, "B", "A")); path.Add(back); flows.Add((new Flow().Set(path.ToArray()), x => x.Main));
            }
            else
            {
                flows.Add((new Flow().Set(inside, toMeter, ThroughMeter(a1.Prop), Next(Pin(a1, "Minus"), A(0), new V3(1.1, 0, 1.75), new V3(1.1, 0, 1.45), new V3(0.9, 0, 0.25), new V3(-2.2, 0, 0.15), new V3(-2.4, 0, -0.35)).Path), x => x.Main));
                var home = branchMeter   // from bulb 1, past A₂ if it is there, to the switch
                    ? Next(B(0), Pin(third, "Plus"), new V3(1.35, 0, -0.35), new V3(1.45, 0, 1.75)).Path.Concat(ThroughMeter(third.Prop)).Concat(Next(Pin(third, "Minus"), swich.Anchor("B"), new V3(far + 0.45, 0, 1.8), new V3(far + 0.3, 0, row)).Path)
                    : Next(B(0), swich.Anchor("B"), new V3(far - 0.15, 0, -0.35), new V3(far - 0.15, 0, row - 0.3)).Path;
                flows.Add((new Flow().Set(ThroughLamp(bulbs[0].Prop), home), x => x.Branch)); flows.Add((new Flow().Set(Through(swich, "B", "A"), back), x => x.Main));
                var down = new List<V3>();
                for (int i = 1; i < n; i++)
                {
                    int k = i; down.AddRange(Next(A(i - 1), A(i)).Path); double x0 = far - 0.15 + 0.13 * i;
                    flows.Add((new Flow().Set(down.ToList(), ThroughLamp(bulbs[i].Prop), Next(B(i), swich.Anchor("B"), new V3(x0, 0, bulbs[i].Prop.At.Z), new V3(x0, 0, row - 0.3)).Path), x => x.Bulbs > k ? x.Branch : 0));
                }
            }
            if (first) { Hang(0, v1, "Plus", P(0)); Hang(1, v1, "Minus", M(s.Cells - 1)); }
            if (second) { Hang(2, third, "Plus", B(0)); Hang(3, third, "Minus", A(0)); }
            void Hang(int i, Dial d, string pin, V3 to) { drapes[i].Shape.Visible = true; Drape(drapes[i], Pin(d, pin), to); }
        }

        /// <summary>Moves the meters, the switch, the light and the charge.</summary>
        protected void Run(double dt)
        {
            ReadMeters(dt); swich["Lever"].Turn = new V3(0, 0, now.Closed ? 0 : 38);
            for (int i = 0; i < 3; i++) { double to = i < now.Bulbs ? now.Bright : 0; shine[i] = dt == 0 ? to : Ease(shine[i], to, 6, dt); Shine(bulbs[i], i < now.Bulbs ? shine[i] : 0); }
            Scene.Dots.Clear(); foreach (var (flow, amps) in flows) if (amps(now) > 0) Move(flow, amps(now) * 1.6, dt, 0.42);
        }
    }
}
