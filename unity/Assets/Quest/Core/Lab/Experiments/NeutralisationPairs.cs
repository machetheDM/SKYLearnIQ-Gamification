using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Any of five acids meets any of five bases. The learner follows the proton, completes the equation and names the
    /// salt, and then adds the base from a burette to compare the end point with the equivalence point.
    /// </summary>
    public class NeutralisationPairs : AcidsExperiment
    {
        class AnAcid
        {
            public string Formula, Name, Anion, Salt, Half; public int H; public bool Strong; public double[] Ka;
            public (double x, double y)[] Seats;        // where its protons sit, beside the ion of AtpIonsAtoms
            public double Lift;                         // moves the name above the highest atom
        }
        class ABase { public string Formula, Name, Metal, Ion, Taker, Made; public int Takes, Ions; public bool Strong; public (double x, double y)[] Seats; public bool Gas => Made == "H₂CO₃"; }

        static readonly AnAcid[] acids =
        {
            new AnAcid { Formula = "HCl", Name = "hydrochloric acid", Anion = "Cl⁻", Salt = "chloride", H = 1, Strong = true, Seats = new[] { (0.34, 0.0) } },
            new AnAcid { Formula = "HNO₃", Name = "nitric acid", Anion = "NO₃⁻", Salt = "nitrate", H = 1, Strong = true, Seats = new[] { (0.5, -0.2) }, Lift = 0.09 },
            new AnAcid { Formula = "H₂SO₄", Name = "sulphuric acid", Anion = "SO₄²⁻", Salt = "sulphate", H = 2, Strong = true, Seats = new[] { (0.44, 0.3), (0.44, -0.3) }, Lift = 0.1 },
            new AnAcid { Formula = "CH₃COOH", Name = "ethanoic acid", Anion = "CH₃COO⁻", Salt = "ethanoate", H = 1, Ka = new[] { AcidBase.Ethanoic }, Half = "CH₃COO⁻", Seats = new[] { (0.4, -0.23) }, Lift = 0.09 },
            new AnAcid { Formula = "(COOH)₂", Name = "oxalic acid", Anion = "(COO)₂²⁻", Salt = "oxalate", H = 2, Ka = new[] { 6.0e-2, 6.1e-5 }, Half = "H(COO)₂⁻", Seats = new[] { (0.46, 0.34), (0.46, -0.34) }, Lift = 0.13 },
        };
        static readonly ABase[] bases =
        {
            new ABase { Formula = "NaOH", Name = "sodium hydroxide", Metal = "sodium", Ion = "Na⁺", Taker = "OH⁻", Made = "H₂O", Takes = 1, Ions = 1, Strong = true, Seats = new[] { (-0.24, 0.06) } },
            new ABase { Formula = "KOH", Name = "potassium hydroxide", Metal = "potassium", Ion = "K⁺", Taker = "OH⁻", Made = "H₂O", Takes = 1, Ions = 1, Strong = true, Seats = new[] { (-0.24, 0.06) } },
            new ABase { Formula = "NH₃", Name = "ammonia", Metal = "ammonium", Ion = "NH₄⁺", Taker = "NH₃", Made = "NH₄⁺", Takes = 1, Ions = 0, Seats = new[] { (-0.25, 0.0) } },
            new ABase { Formula = "NaHCO₃", Name = "sodium hydrogen carbonate", Metal = "sodium", Ion = "Na⁺", Taker = "HCO₃⁻", Made = "H₂CO₃", Takes = 1, Ions = 1, Seats = new[] { (-0.42, 0.27) } },
            new ABase { Formula = "Na₂CO₃", Name = "sodium carbonate", Metal = "sodium", Ion = "Na⁺", Taker = "CO₃²⁻", Made = "H₂CO₃", Takes = 2, Ions = 2, Seats = new[] { (-0.42, 0.27), (-0.42, -0.27) } },
        };
        static readonly string[] Metals = { "sodium", "potassium", "ammonium" }, Salts = acids.Select(a => a.Salt).ToArray();
        static readonly (int p, int n)[] Ratios = { (1, 1), (1, 2), (2, 1) };
        const double X = -1.2, Start0 = 20, Strength = 0.1, Dissolves = 0.034;      // cm³ of acid, mol·dm⁻³ of both, mol·dm⁻³ of CO₂ in water at 25 °C and 1 atm

        LabChoice part, acidPick, basePick, ratio, first, second, ions, indicator, predict;
        AtpIonsBoard board; Prop acidBottle, baseBottle, stand, burette, beaker, probe, meter; readonly List<Prop> flaskProps = new List<Prop>();
        Sign acidLabel, baseLabel, head, line1, line2, big1, big2, big3, display, endTag, evenTag, beakerName, baseName; Shape endLine, evenLine, stream, cable; Emitter bubbles;
        readonly Sign[] anionNames = new Sign[2], waterNames = new Sign[2], baseNames = new Sign[2], ionNames = new Sign[2], gas = new Sign[2];
        AtpIonsLens lens;
        int stage; double clock, time, added; bool running, solved, wrong; readonly List<double> passed = new List<double>();
        int lastBase;

        public override string Id => "neutralisation";
        public override string Title => "Acid meets base: follow the proton";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See what the ions do when an acid neutralises a base, and find out what salt is left.";
        public override string[] Method => new[]
        {
            "Choose an acid and a base. In part 1, take one step at a time and follow the orange protons.",
            "In part 2, balance the equation and name the salt. Do this for at least three pairs. One of them must have a diprotic acid.",
            "In part 3, predict whether the solution at the equivalence point is acidic, neutral or basic. Then add the base.",
            "Compare the end point with the equivalence point. Try another indicator, and try ethanoic acid."
        };
        public override string[] Safety => new[] { "Acids and bases burn skin and eyes. Wear goggles and gloves.", "Oxalic acid is poisonous. Never use your mouth on a pipette.", "Neutralisation gives off heat. Use dilute solutions." };
        public override string Model => "The board shows only the particles that take part, and a few water molecules. In a real solution there are far more. H₂SO₄ is taken as completely ionised, as in your exams. With a carbonate most of the CO₂ bubbles out, but some stays dissolved. The burette adds the base much faster than you would.";
        public override string[] DataSheet => new[] { "Methyl orange: pH 3,1 to 4,4 (red to yellow)", "Bromothymol blue: pH 6,0 to 7,6 (yellow to blue)", "Phenolphthalein: pH 8,3 to 10,0 (colourless to pink)", "n<sub>a</sub> ÷ n<sub>b</sub> = c<sub>a</sub>V<sub>a</sub> ÷ c<sub>b</sub>V<sub>b</sub>" };

        AnAcid A => acids[acidPick.Index];
        ABase B => bases[basePick.Index];
        /// <summary>Protons that move in one balanced reaction, and the numbers in the equation.</summary>
        int Protons => Math.Max(A.H, B.Takes);
        int AcidCount => Protons / A.H;
        int BaseCount => Protons / B.Takes;
        public double Equivalence => Start0 * A.H / B.Takes;

        protected override void Build()
        {
            board = new AtpIonsBoard(Scene, 0, 0.9, 1.27); board.Prop.At = new V3(0, -2.3, 0.9); board.Prop.Tap = "next";
            head = board.Words(0, 1.08, 0.21, "0F172A"); line1 = board.Words(0, -0.84, 0.21, "0F172A"); line2 = board.Words(0, -1.09, 0.19, "475569");
            big1 = board.Words(0, 0.62, 0.3); big2 = board.Words(0, 0.12, 0.3); big3 = board.Words(0, -0.5, 0.22, "15803D");
            for (int i = 0; i < 2; i++) { anionNames[i] = board.Words(0, 0, 0.17, "B91C1C"); waterNames[i] = board.Words(0, 0, 0.17, "475569"); baseNames[i] = board.Words(0, 0, 0.17, "1D4ED8"); ionNames[i] = board.Words(0, 0, 0.17, "6D28D9"); gas[i] = board.Words(0, 0, 0.17, "374151"); }
            acidBottle = Scene.Add("Bottle", -1.5, 0, -0.9); baseBottle = Scene.Add("Bottle", 1.5, 0, -0.9); acidBottle.Tap = "acid"; baseBottle.Tap = "base";
            acidLabel = Scene.Display(acidBottle, "Label", 0.18, "B91C1C"); baseLabel = Scene.Display(baseBottle, "Label", 0.18, "1D4ED8");

            stand = Scene.Add("Stand", X); stand.Scale = 0.82; stand["Clamp"].Move = new V3(0, 3.4 / 0.82, 0);
            burette = Scene.Add("Burette", X, 1.5); burette.Scale = 0.7; burette.Liquid.Alpha = 0.6; burette.Liquid.Colour = "BFDDF0"; burette.Tap = "run";
            beaker = Scene.Add("BeakerSmall", X, 0.1, 0); beaker.Scale = 1.5; beaker.Tap = "run";
            probe = Scene.Add("PhProbe", X + 0.2, 0.26, -0.1); probe.Turn = new V3(-4, 0, -14);
            meter = Scene.Add("PhMeter", 0.95, 0, -0.5, 4); display = Scene.Display(meter, "Display", 0.26);
            flaskProps.AddRange(new[] { stand, burette, beaker, probe, meter });
            cable = Scene.Shape("1F2937"); cable.Cable(probe.Anchor("Cable"), meter.Anchor("Socket"), 0.3);
            stream = Scene.Shape("BFDDF0", 0.7); endLine = Scene.Shape("C2410C", 1, true); evenLine = Scene.Shape("15803D", 1, true);
            endTag = Scene.Label("", 0, 0, 0, 0.23, "C2410C"); evenTag = Scene.Label("", 0, 0, 0, 0.23, "15803D");
            beakerName = Scene.Label("", X, -0.36, -0.7, 0.23); baseName = Scene.Label("", X - 1.3, 1.95, 0, 0.23, "1D4ED8");
            bubbles = Scene.Emit(new Emitter { At = new V3(X, 0.16, 0), Colour = "FFFFFF", Size = 0.03, Life = 2, Spread = 0.25, Speed = new V3(0, 0.4, 0), Alpha = 0.8 });
            lens = new AtpIonsLens(Scene, 2.45, 2.95, 0.4, -62, 1.12);

            part = Choice("part", "Part", new[] { "1 Follow the proton", "2 Equation and salt", "3 Add the base" }, () => { Reset(); Message = part.Index == 0 ? "Take one step at a time. Follow the orange protons." : part.Index == 1 ? "Balance the equation. Then build the name and the formula of the salt." : $"The beaker holds 20 cm³ of the acid. Both solutions are 0,1 mol·dm⁻³. What will the pH be like at the equivalence point? Predict first."; });
            acidPick = Choice("acid", "Acid", acids.Select(a => a.Formula).ToArray(), Pair); basePick = Choice("base", "Base", bases.Select(b => b.Formula).ToArray(), Pair);
            var next = Button("next", "Put them in water", Next, true); next.Visible = () => part.Index == 0; next.Enabled = () => time > 1.9 || stage == 0;
            next.Text = () => stage == 0 ? "Put them in water" : stage == 1 ? "Let them meet" : stage == 2 ? "What is left?" : "Start again";
            ratio = Choice("ratio", "Acid : base in the equation", new[] { "1 : 1", "1 : 2", "2 : 1" }, Edit);
            first = Choice("first", "First part of the salt's name", Metals, Edit); second = Choice("second", "Second part of the salt's name", Salts, Edit); second.Index = 1;
            ions = Choice("ions", "Ions in the salt (positive : negative)", new[] { "1 : 1", "1 : 2", "2 : 1" }, Edit); ions.Index = 1;
            var check = Button("check", "Check my equation", Check, true); check.Enabled = () => !solved;
            ratio.Visible = first.Visible = second.Visible = ions.Visible = check.Visible = () => part.Index == 1;
            indicator = Choice("indicator", "Indicator", Indicator.All.Select(i => i.Name).ToArray(), () => { Reset(); Message = $"{indicator.Picked} is in the beaker. A fresh 20 cm³ of the acid is ready."; }); indicator.Index = 2;
            predict = Choice("predict", "At the equivalence point the solution will be", new[] { "Acidic", "Neutral", "Basic" }); predict.Index = 1;
            var run = Button("run", "Add the base", Run, true); run.Text = () => running ? "Close the tap" : Over ? "Start again" : added > 0 ? "Add more base" : "Add the base";
            indicator.Visible = predict.Visible = run.Visible = () => part.Index == 2; predict.Enabled = () => added == 0;
            Read("Base added", () => part.Index == 2 ? One(added) + " cm³" : "–");
            Reset(); Message = "Choose an acid and a base. The orange balls are the protons that the acid can give away.";
            Ask();
        }

        void Pair()
        {
            string note = "";
            if (!A.Strong && (B.Taker == "NH₃" || part.Index == 2 && B.Gas))
            {
                // Keep what the learner has just chosen, and change the other one.
                if (basePick.Index != lastBase) acidPick.Index = 0; else basePick.Index = 0;
                note = lastBase != basePick.Index && basePick.Index != 0 ? $"{B.Name} is a weak base, so it is used with a strong acid here. The acid is now HCl. " : "A weak acid is used with a strong base here. The base is now NaOH. ";
                note = note.Substring(0, 1).ToUpperInvariant() + note.Substring(1);
            }
            Reset(); int h = A.H;
            Message = note + $"{Capital(A.Name)} is {(A.Strong ? "strong" : "weak")} and {(h == 1 ? "monoprotic: it can give away one proton" : "diprotic: it can give away two protons")}.";
        }
        static string Capital(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);

        /// <summary>A fresh start for this pair, and only the things that belong to this part.</summary>
        void Reset()
        {
            lastBase = basePick.Index;
            if (part.Index == 2 && !A.Strong && B.Gas) { basePick.Index = lastBase = 0; }
            stage = 0; clock = 0; time = 0; added = 0; running = solved = wrong = false; passed.Clear();
            int p = part.Index; Scene.Look(p == 2 ? 0.25 : 0, 2.6, 0, 11.4, p == 2 ? 2 : 0, 5);
            board.Visible = p < 2; acidBottle.Visible = baseBottle.Visible = acidLabel.Visible = baseLabel.Visible = p < 2;
            foreach (var f in flaskProps) f.Visible = p == 2;
            display.Visible = cable.Visible = beakerName.Visible = baseName.Visible = lens.Visible = p == 2; stream.Visible = endLine.Visible = evenLine.Visible = endTag.Visible = evenTag.Visible = false; bubbles.Rate = 0;
            acidLabel.Size = A.Formula.Length > 5 ? 0.125 : 0.18; baseLabel.Size = B.Formula.Length > 5 ? 0.15 : 0.18; acidLabel.Text = A.Formula; baseLabel.Text = B.Formula; beakerName.Text = $"20 cm³ {A.Formula}"; baseName.Text = $"{B.Formula}\nin the burette";
        }

        // ---- part 1: the particles
        void Next()
        {
            stage = (stage + 1) % 4; clock = 0; time = 0;
            Message = stage == 0 ? "Choose another acid or base, or look at the same pair again."
                : stage == 1 ? (A.Strong ? $"Arrhenius: an acid forms H₃O⁺ ions in water. {A.Formula} is strong: every molecule ionises." : $"Arrhenius: an acid forms H₃O⁺ ions in water. {A.Formula} is weak: only a few molecules ionise, and they form again.") + (B.Taker == "OH⁻" ? " A base forms OH⁻ ions in water." : $" A base forms OH⁻ ions in water. {B.Taker} is a weak base and makes only a few.")
                : stage == 2 ? $"Lowry–Brønsted: an acid is a proton donor and a base is a proton acceptor. {(A.Strong ? "H₃O⁺" : A.Formula)} gives, and {B.Taker} takes." + (Protons == 2 ? " Count the protons: two move." : "")
                : (B.Gas ? "With a carbonate you also get carbon dioxide gas. " : "") + $"The {B.Ion} and {A.Anion} ions are left in the water. Together they are the salt.";
        }

        static double Row(int i, int count) => count == 1 ? 0.04 : i == 0 ? 0.42 : -0.38;
        const double AcidU = -2.0, WaterU = -0.75, BaseU = 0.75, IonU = 2.0, Big = 0.66;

        void Particles()
        {
            double k = Smooth(time / 1.7); int n = Protons; bool strong = A.Strong;
            for (int i = 0; i < 2; i++) { anionNames[i].Text = waterNames[i].Text = baseNames[i].Text = ionNames[i].Text = gas[i].Text = ""; }
            void Name(Sign s, double u, double v, string text) { s.At = board.Local(u, v + 0.35); s.Text = text; }
            bool wet = stage > 0;
            // The acid's own part, and the ions of the base.
            for (int i = 0; i < AcidCount; i++)
            {
                double v = Row(i, AcidCount); board.Molecule(AcidU, v, A.Anion, Big);
                Name(anionNames[i], AcidU, v + A.Lift, stage == 0 || !strong && stage == 1 || k < 0.5 && (strong ? stage == 1 : stage == 2) ? A.Formula : A.Anion);
            }
            for (int i = 0; i < BaseCount * B.Ions; i++)
            {
                int c = BaseCount * B.Ions; double v = Row(i, c), u = stage == 0 ? BaseU + 0.62 : stage == 1 ? BaseU + 0.62 + (IonU - BaseU - 0.62) * k : IonU;
                board.Molecule(u, v, B.Ion, Big); if (wet) Name(ionNames[i], u, v, B.Ion);
            }
            // Water takes the protons of a strong acid. A weak acid gives one, and takes it back.
            bool water = wet && (strong || stage == 1); double hop = !strong && stage == 1 ? Math.Pow(Math.Sin(Math.Min(1, clock / 3.2 % 1.4) * Math.PI), 2) : 0;
            if (water) for (int i = 0; i < (strong ? n : 1); i++)
            {
                int c = strong ? n : 1; double v = Row(i, c); double show = stage == 1 ? Math.Min(1, time * 3) : 1; board.Molecule(WaterU, v, "H₂O", Big * show);
                bool has = strong ? stage == 1 ? k > 0.5 : stage == 2 && k < 0.5 : hop > 0.5; Name(waterNames[i], WaterU, v, has ? "H₃O⁺" : "H₂O");
            }
            // The base.
            for (int i = 0; i < BaseCount; i++)
            {
                double v = Row(i, BaseCount);
                if (stage == 3 && B.Gas)
                {
                    // H₂CO₃ falls apart: water stays, carbon dioxide rises out of the board.
                    board.Molecule(BaseU, v - 0.05, "H₂O", Big); Name(baseNames[i], BaseU + 0.1, v - 0.05, "H₂O");
                    double up = (clock * 0.22 + i * 0.5) % 1, cu = BaseU + (i == 0 ? 0.55 : -0.6) + 0.06 * Math.Sin(clock * 3), cv = v + (1.3 - v) * up; board.Molecule(cu, cv, "CO₂", Big * Math.Min(1, Math.Min(up, 1 - up) * 8));
                    if (up > 0.08 && up < 0.6) { gas[i].At = board.Local(cu, cv - 0.24); gas[i].Text = "CO₂"; }
                }
                else
                {
                    board.Molecule(BaseU, v, B.Taker, Big);
                    Name(baseNames[i], BaseU, v + (!B.Gas ? 0 : BaseCount == 1 ? 0.13 : 0.08), stage == 0 ? B.Formula : stage > 2 || stage == 2 && k > 0.6 ? B.Made : B.Taker);
                }
            }
            // The protons, always orange.
            if (!(stage == 3 && B.Gas)) for (int i = 0; i < n; i++)
            {
                int a = i / A.H, b = i / B.Takes; var sa = A.Seats[i % A.H]; var sb = B.Seats[i % B.Takes];
                double au = AcidU + sa.x * Big, av = Row(a, AcidCount) + sa.y * Big, wu = WaterU, wv = Row(i, strong ? n : 1) - 0.25 * Big, bu = BaseU + sb.x * Big, bv = Row(b, BaseCount) + sb.y * Big;
                double u, v;
                if (stage == 0) { u = au; v = av; }
                else if (stage == 1) { double t = strong ? k : i == 0 ? hop : 0; u = au + (wu - au) * t; v = av + (wv - av) * t; }
                else { double t = stage == 2 ? k : 1; double fu = strong ? wu : au, fv = strong ? wv : av; u = fu + (bu - fu) * t; v = fv + (bv - fv) * t + 0.12 * Math.Sin(Math.PI * t); }
                board.Ball(u, v, 0.125 * Big, AtpIonsAtoms.Proton, 0.4);
            }
            head.Text = stage == 0 ? "Before: the acid and the base" : stage == 1 ? "Arrhenius: ions form in water" : stage == 2 ? "Lowry–Brønsted: protons move" : "What is left";
            string N(int c) => c == 1 ? "" : c.ToString(); string arrow = strong ? " → " : " ⇌ ";
            if (stage == 0) { line1.Text = $"{Capital(A.Name)} and {B.Name}"; line2.Text = "Orange: a proton that the acid can give away"; }
            else if (stage == 1)
            {
                line1.Text = $"{A.Formula} + {N(A.H)}H₂O{arrow}{N(A.H)}H₃O⁺ + {A.Anion}";
                line2.Text = B.Taker == "OH⁻" ? $"{B.Formula} → {B.Ion} + OH⁻" : $"{B.Taker} + H₂O ⇌ {(B.Taker == "NH₃" ? "NH₄⁺" : B.Taker == "CO₃²⁻" ? "HCO₃⁻" : "H₂CO₃")} + OH⁻";
            }
            else if (stage == 2)
            {
                string donor = strong ? N(n) + "H₃O⁺" : N(AcidCount) + A.Formula, left = strong ? N(n) + "H₂O" : N(AcidCount) + A.Anion;
                line1.Text = strong && B.Made == "H₂O" ? $"{donor} + {N(n)}OH⁻ → {2 * n}H₂O" : $"{donor} + {N(BaseCount)}{B.Taker} → {left} + {N(BaseCount)}{B.Made}";
                line2.Text = $"Conjugate pairs: {(strong ? "H₃O⁺ / H₂O" : $"{A.Formula} / {A.Half}")} and {(B.Takes == 2 ? "HCO₃⁻" : B.Made)} / {B.Taker}";
            }
            else { line1.Text = B.Gas ? "H₂CO₃ → H₂O + CO₂" : B.Made == "H₂O" ? "The protons are now part of water" : "NH₃ took the protons and became NH₄⁺"; line2.Text = $"The salt: {B.Ion} and {A.Anion} ions in water"; }
            line1.Size = head.Size * (line1.Text.Length > 38 ? 0.86 : 1); line2.Size = head.Size * (line2.Text.Length > 46 ? 0.76 : 0.9);
        }
        static double Smooth(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }

        // ---- part 2: the equation
        static string Salt(int metal, int anion, int plus, int minus)
        {
            string m = new[] { "Na", "K", "NH₄" }[metal], a = new[] { "Cl", "NO₃", "SO₄", "CH₃COO", "(COO)₂" }[anion]; string two = "₂";
            if (anion > 2) return (minus == 2 ? $"({a}){two}" : a) + (plus == 2 && metal == 2 ? $"({m}){two}" : m + (plus == 2 ? two : ""));
            return (plus == 2 ? metal == 2 ? $"({m}){two}" : m + two : m) + (minus == 2 ? anion == 0 ? a + two : $"({a}){two}" : a);
        }
        string RightSalt => Salt(Array.IndexOf(Metals, B.Metal), acidPick.Index, A.H, 1);
        static string Count(int n) => n == 1 ? "" : n.ToString();
        /// <summary>The products after the salt.</summary>
        string Rest { get { int water = B.Gas ? BaseCount : B.Made == "H₂O" ? Protons : 0; return (water == 0 ? "" : $" + {Count(water)}H₂O") + (B.Gas ? $" + {Count(BaseCount)}CO₂" : ""); } }
        public string Equation => $"{Count(AcidCount)}{A.Formula} + {Count(BaseCount)}{B.Formula} → {Count(AcidCount)}{RightSalt}{Rest}";

        void Edit() { solved = wrong = false; Message = "Check your equation when it is complete."; }

        void Check()
        {
            var r = Ratios[ratio.Index]; var s = Ratios[ions.Index]; wrong = true;
            if (first.Picked != B.Metal) Message = B.Taker == "NH₃" ? "Ammonia takes a proton. What is the name of the NH₄⁺ ion?" : "The first part of the name comes from the base. Which positive ion does it have?";
            else if (second.Picked != A.Salt) Message = $"The second part of the name comes from the acid. Which ion is left when {A.Formula} has given its protons away?";
            else if (s != (A.H, 1)) Message = $"The salt has no charge. The ions are {B.Ion} and {A.Anion}. How many of each do you need?";
            else if (r.p * A.H != r.n * B.Takes) Message = $"Count the protons. Each {A.Formula} gives {A.H}, and each {B.Formula} takes {B.Takes}. The two totals must be the same.";
            else { solved = true; wrong = false; Message = $"Right. {Capital(A.Name)} and {B.Name} give {B.Metal} {A.Salt}{(B.Gas ? ", water and carbon dioxide" : B.Made == "H₂O" ? " and water" : "")}."; }
        }

        void EquationBoard()
        {
            var r = Ratios[ratio.Index]; var s = Ratios[ions.Index];
            head.Text = "Complete the equation";
            big1.Text = $"{Count(r.p)}{A.Formula} + {Count(r.n)}{B.Formula} →";
            big2.Text = solved ? $"{Count(AcidCount)}{RightSalt}{Rest}" : Salt(first.Index, second.Index, s.p, s.n) + " + …";
            big2.Colour = solved ? "15803D" : wrong ? "B91C1C" : "0F172A";
            big3.Text = solved ? $"The salt is {B.Metal} {A.Salt}" : $"My salt: {first.Picked} {second.Picked}"; big3.Colour = solved ? "15803D" : "475569";
            line1.Text = ""; line2.Text = solved ? $"{AcidCount} mol of acid needs {BaseCount} mol of base" : "";
        }

        // ---- part 3: the burette
        /// <summary>The pH after v cm³ of the base, from the ionisation constants.</summary>
        public double PH(double v)
        {
            double all = Start0 + v, acid = Start0 * Strength / all, b = v * Strength / all, minus = A.Strong ? A.H * acid : 0, plus = B.Ions * b; var weak = new List<AcidBase.Weak>();
            if (!A.Strong) weak.Add(new AcidBase.Weak(acid, 0, A.Ka));
            if (B.Taker == "NH₃") weak.Add(new AcidBase.Weak(b, 1, AcidBase.Ammonium));
            if (B.Gas) { double used = Math.Min(b, A.H * acid / B.Takes); weak.Add(new AcidBase.Weak(Math.Min(used, Dissolves) + b - used, 0, AcidBase.Carbonic1, AcidBase.Carbonic2)); }
            return AcidBase.PH(plus, minus, weak.ToArray());
        }
        Indicator Ind => Indicator.All[indicator.Index];
        /// <summary>The volume at which the indicator is halfway through its change, or null if 50 cm³ is not enough.</summary>
        public double? EndPoint
        {
            get
            {
                double low = 0, high = 50, half = (Ind.Low + Ind.High) / 2; if (PH(high) < half) return null;
                for (int i = 0; i < 40; i++) { double m = (low + high) / 2; if (PH(m) < half) low = m; else high = m; }
                return high;
            }
        }
        bool Same => EndPoint is double e && Math.Abs(e - Equivalence) < 0.3;
        IEnumerable<double> Stops => new[] { Equivalence }.Concat(EndPoint is double e && !Same ? new[] { e } : new double[0]).OrderBy(x => x);
        double Last => Math.Min(50, Stops.Last() + 4);
        bool Over => added >= Last - 1e-6;

        void Run()
        {
            if (running) { running = false; Message = $"{One(added)} cm³ of base added."; return; }
            if (Over) { Reset(); Message = "Fresh acid, and a full burette. Try another indicator or another pair."; return; }
            running = true; Message = Stops.All(passed.Contains) ? "A little more base, to see what happens." : "Watch the pH meter and the colour.";
        }

        void AddBase(double dt)
        {
            double before = added, next = Stops.Where(s => !passed.Contains(s)).DefaultIfEmpty(Last).First(), to = Math.Min(next, before + Math.Min(3.2, 0.35 + 2 * Math.Abs(next - before)) * dt);
            added = to;
            if (to < next - 1e-9) return;
            running = false; added = next;
            if (passed.Contains(next) || !Stops.Contains(next)) { Message = Verdict(); return; }
            passed.Add(next);
            if (next == Equivalence)
            {
                double ph = PH(added); string nature = Nature;
                Message = $"Equivalence point: the acid and the base have reacted in exactly the ratio of the equation, {AcidCount} : {BaseCount}. " + (Same ? "The indicator changes here too: that is the end point. " : "")
                    + $"pH {One(ph)}: {nature.ToLowerInvariant()}. " + (predict.Picked == nature ? "Your prediction was right. " : "") + Why;
            }
            else Message = $"End point: {Ind.Name.ToLowerInvariant()} changes colour now, " + (added < Equivalence ? "but there is still acid in the beaker. " : "but there is already too much base in the beaker. ") + "This is not the equivalence point.";
        }
        public string Nature { get { double ph = PH(Equivalence); return ph < 6.95 ? "Acidic" : ph > 7.05 ? "Basic" : "Neutral"; } }
        string Why => B.Gas ? $"{B.Ion} and {A.Anion} don't react with water, but some CO₂ is still dissolved and forms H₂CO₃." : B.Taker == "NH₃" ? "NH₄⁺ gives protons to water and forms H₃O⁺. This is hydrolysis."
            : A.Strong ? $"{B.Ion} and {A.Anion} don't react with water." : $"{A.Anion} takes protons from water and leaves OH⁻. This is hydrolysis.";
        string Verdict() => Same ? $"{Ind.Name} is a good choice for this pair: its end point is at the equivalence point." : EndPoint is double e
            ? $"End point {One(e)} cm³, equivalence point {One(Equivalence)} cm³. {Ind.Name} is a poor choice for this pair. Try another indicator." : $"{Ind.Name} never changed colour completely. It is a poor choice for this pair. Try another indicator.";

        void Beaker(double dt)
        {
            if (running) AddBase(dt);
            double ph = PH(added), f = added / Equivalence;
            burette.Liquid.Volume = 38.54 - 0.7222 * added;     // so that the liquid follows the marks on the glass
            beaker.Liquid.Volume = 20 + added; beaker.Liquid.Colour = Ind.Colour(ph); beaker.Liquid.Alpha = Ind.Alpha(ph) * 0.92;
            shown = dt == 0 || added == 0 ? ph : Ease(shown, ph, 14, dt); display.Text = "pH " + One(shown);
            burette["Tap"].Turn = new V3(0, 0, running ? 90 : 0);
            stream.Visible = false; if (running) Pour(stream, burette.Anchor("Tip"), beaker.Surface, 0.014, "BFDDF0");
            bubbles.Rate = B.Gas && running && f < 1 ? 30 : 0; bubbles.Ceiling = beaker.Surface.Y;
            double y(double v) => burette.Place(new V3(0, 4.75 - 0.076 * v, 0)).Y;
            void Tag(Sign s, Shape l, bool on, double v, double side, string text)
            {
                s.Visible = l.Visible = on; if (!on) return;
                s.Text = text; s.At = new V3(X + side * 1.25, y(v), -0.15); l.Tube(new[] { new V3(X + side * 0.05, y(v), -0.08), new V3(X + side * 0.7, y(v), -0.12) }, 0.014, 6);
            }
            Tag(evenTag, evenLine, passed.Contains(Equivalence), Equivalence, 1, $"Equivalence\npoint {One(Equivalence)} cm³");
            Tag(endTag, endLine, EndPoint is double e && (Same ? passed.Contains(Equivalence) : passed.Contains(e)), EndPoint ?? 0, EndPoint < Equivalence - 6 ? 1 : -1, $"End point\n{One(EndPoint ?? 0)} cm³");

            // Ions in the beaker: eight protons of acid at the start.
            int gone = Math.Min(8, (int)Math.Floor(8 * f + 1e-6)), anions = 8 / A.H, metal = B.Ions * (int)Math.Round(Math.Min(12, 8 * f) / B.Takes), extra = f > 1.001 ? Math.Max(1, (int)Math.Round(8 * (f - 1) / B.Takes)) : 0; extra = Math.Min(5, extra);
            var what = new List<(string, int)>(); string third;
            if (B.Taker == "NH₃") metal = gone;
            if (A.Strong) { what.Add((A.Anion, anions)); if (f < 0.999) what.Add(("H₃O⁺", Math.Max(1, 8 - gone))); third = "H₃O⁺"; }
            else { int whole = f < 0.999 ? Math.Max(1, (8 - gone) / A.H) : 0; what.Add((A.Anion, anions - whole)); if (whole > 0) what.Add((A.Formula, whole)); third = A.Formula; }
            what.Add((B.Ion, metal)); if (extra > 0) { what.Add((B.Taker, extra)); }
            if (f >= 0.999) { third = B.Taker; if (extra == 0) { if (B.Taker == "NH₃") { what.Add(("H₃O⁺", 1)); third = "H₃O⁺"; } else if (!A.Strong) what.Add(("OH⁻", 1)); else third = "H₂O"; } }
            what.Add(("H₂O", f >= 0.999 && extra == 0 ? 3 : 2));
            lens.Set(new[] { B.Ion, A.Anion, third }, what.ToArray()); lens.Step(dt);
        }
        double shown;

        protected override void Tick(double dt)
        {
            clock += dt; time += dt; Scene.Dots.Clear(); int p = part.Index;
            if (p != 1) big1.Text = big2.Text = big3.Text = "";
            if (p == 0) Particles();
            else if (p == 1) { for (int i = 0; i < 2; i++) anionNames[i].Text = waterNames[i].Text = baseNames[i].Text = ionNames[i].Text = gas[i].Text = ""; EquationBoard(); }
            else Beaker(dt);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Lowry–Brønsted theory", Marks = 2, Ask = "NH<sub>3</sub>(g) + HCl(g) → NH<sub>4</sub>Cl(s) takes place without any water. Why is NH<sub>3</sub> a base in this reaction?",
                Options = new[] { "It accepts a proton from HCl", "It donates a proton to HCl", "It forms OH<sup>−</sup> ions in water", "It accepts an electron from HCl" }, Right = 0,
                Why = "In the Lowry–Brønsted theory a base is a proton acceptor. NH₃ accepts H⁺ and becomes NH₄⁺. The Arrhenius theory needs water, so it can't explain this reaction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "donor-acceptor-swapped", Help = "NH₃ becomes NH₄⁺. Did it get a proton or lose one?" }, new Slip { Option = 2, Code = "arrhenius-without-water", Help = "That is the Arrhenius theory. Is there water in this reaction?" },
                    new Slip { Option = 3, Code = "proton-electron", Help = "Acids and bases exchange another particle, not electrons. Which one was orange on the board?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Equation and salt", Marks = 2, Ask = "Which equation for the reaction of nitric acid with potassium carbonate is right?",
                Options = new[] { "2HNO<sub>3</sub> + K<sub>2</sub>CO<sub>3</sub> → 2KNO<sub>3</sub> + H<sub>2</sub>O + CO<sub>2</sub>", "HNO<sub>3</sub> + K<sub>2</sub>CO<sub>3</sub> → K<sub>2</sub>NO<sub>3</sub> + H<sub>2</sub>O + CO<sub>2</sub>", "2HNO<sub>3</sub> + K<sub>2</sub>CO<sub>3</sub> → 2KNO<sub>3</sub> + H<sub>2</sub>CO<sub>3</sub> + CO<sub>2</sub>", "2HNO<sub>3</sub> + K<sub>2</sub>CO<sub>3</sub> → 2KNO<sub>3</sub> + 2H<sub>2</sub>O" }, Right = 0,
                Why = "CO₃²⁻ takes two protons, and each HNO₃ gives one. A carbonate gives a salt, water and carbon dioxide. The salt is potassium nitrate, KNO₃.",
                Slips =
                {
                    new Slip { Option = 1, Code = "wrong-salt-formula", Help = "The ions are K⁺ and NO₃⁻. How many of each make a salt with no charge?" }, new Slip { Option = 2, Code = "atoms-not-balanced", Help = "Count the carbon atoms on both sides." },
                    new Slip { Option = 3, Code = "carbonate-gas-forgotten", Help = "Where is the carbon of the carbonate after the reaction? Look at part 1 with Na₂CO₃." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Conjugate acid–base pair", Marks = 2, Ask = "HSO<sub>4</sub><sup>−</sup>(aq) + NH<sub>3</sub>(aq) ⇌ SO<sub>4</sub><sup>2−</sup>(aq) + NH<sub>4</sub><sup>+</sup>(aq). Which one is a conjugate acid–base pair?",
                Options = new[] { "HSO<sub>4</sub><sup>−</sup> and SO<sub>4</sub><sup>2−</sup>", "HSO<sub>4</sub><sup>−</sup> and NH<sub>3</sub>", "SO<sub>4</sub><sup>2−</sup> and NH<sub>4</sub><sup>+</sup>", "HSO<sub>4</sub><sup>−</sup> and NH<sub>4</sub><sup>+</sup>" }, Right = 0,
                Why = "The two members of a conjugate pair differ by one proton, H⁺. HSO₄⁻ is the acid and SO₄²⁻ is its conjugate base. The other pair is NH₄⁺ and NH₃.",
                Slips =
                {
                    new Slip { Option = 1, Code = "pair-is-reactants", Help = "These two react with each other. A conjugate pair has one member on each side of the equation." }, new Slip { Option = 2, Code = "pair-is-products", Help = "These are both products. A conjugate pair has one member on each side." },
                    new Slip { Option = 3, Code = "pair-both-acids", Help = "Both of these can donate a proton, so both are acids. Look for two particles that differ by one H⁺." }
                }
            });
            double v = new[] { 12.0, 14, 16, 18 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Diprotic acid", Marks = 3, Unit = "cm³", Within = 0.005, Ask = $"{Num(v)} cm³ of an HCl solution needs {Num(v)} cm³ of a NaOH solution for neutralisation. The HCl is replaced by the same volume of H<sub>2</sub>SO<sub>4</sub> of the same concentration. What volume of the NaOH solution is needed now?",
                Answer = () => 2 * v,
                Slips = { new Slip { Code = "diprotic-ignored", Value = () => v, Help = "How many protons does one H₂SO₄ give away?" }, new Slip { Code = "ratio-upside-down", Value = () => v / 2, Help = "H₂SO₄ has more protons to give. Will it need more base or less?" } },
                Working = () => new[] { "H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O", "H₂SO₄ is diprotic: 1 mol of acid needs 2 mol of base", $"V = 2 × {Num(v)} = {Num(2 * v)} cm³" }
            });
            Questions.Add(new Question
            {
                Concept = "End point and equivalence point", Marks = 3, Ask = "Ethanoic acid is titrated with sodium hydroxide. Choose all the statements that are right.",
                Options = new[] { "At the equivalence point the acid and the base have reacted completely, in the ratio of the equation", "The end point is where the indicator changes colour", "The solution at the equivalence point is basic", "The solution at the equivalence point is neutral, because all the acid is neutralised", "The end point and the equivalence point are the same with any indicator" },
                Rights = new[] { 0, 1, 2 }, Why = "The CH₃COO⁻ ions of the salt take protons from water and leave OH⁻, so the solution is basic. Phenolphthalein suits this titration. Methyl orange changes far too early.",
                Slips = { new Slip { Option = 3, Code = "equivalence-is-neutral", Help = "Do part 3 with CH₃COOH and NaOH. Read the pH at the equivalence point." }, new Slip { Option = 4, Code = "endpoint-is-equivalence", Help = "Do part 3 with CH₃COOH, NaOH and methyl orange. Compare the two tags on the burette." } }
            });
        }
    }
}
