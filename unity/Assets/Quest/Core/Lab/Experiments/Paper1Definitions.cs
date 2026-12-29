using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A drill of the laws and definitions of Paper 1 (physics). In the 8 sittings from June 2023 to November 2026 they were worth
    /// 14 to 19 marks in every paper, and 23 statements cover all 67 that were asked (docs/exam-scenarios/paper1-subquestions.md).
    /// The marks go only for the key words. The board shows each statement with its key words, hides them to test, and the
    /// questions ask the 23 that the papers asked, most often first. The wording is ours, with the key words that the examination
    /// guidelines name.
    /// </summary>
    public class Paper1Definitions : Experiment
    {
        public class Term
        {
            public string Name, Group, From, Before, Key1, Middle, Key2, After; public int Asked;     // sittings out of 8 that asked it
            public string[] Wrong1, Wrong2;
            public string Text => Before + Key1 + Middle + Key2 + After;
            public string Hidden => Before + "______" + Middle + "______" + After;
            public bool IsLaw => Name.Contains(" law") || Name.Contains("theorem") || Name.StartsWith("Principle") || Name == "Doppler effect";
        }
        static Term T(string group, string from, string name, int asked, string before, string key1, string[] wrong1, string middle, string key2, string[] wrong2, string after = ".")
            => new Term { Group = group, From = from, Name = name, Asked = asked, Before = before, Key1 = key1, Wrong1 = wrong1, Middle = middle, Key2 = key2, Wrong2 = wrong2, After = after };

        public static readonly string[] Groups = { "Forces and motion", "Momentum, work and energy", "Waves and photons", "Electricity" };
        public const int Sittings = 8;
        public static readonly Term[] All =
        {
            T(Groups[0], "Newton's laws", "Newton's first law", 1, "A body stays at ", "rest or moves at constant velocity", new[] { "rest or moves with constant acceleration", "rest or moves in a circle" }, " unless ", "a non-zero resultant (net) force", new[] { "a balanced pair of forces", "its own weight" }, " acts on it."),
            T(Groups[0], "Newton's laws", "Newton's second law", 5, "When a resultant (net) force acts on an object, the object accelerates ", "in the direction of the net force", new[] { "in the direction it was moving", "opposite to the net force" }, ". The acceleration is ", "directly proportional to the net force and inversely proportional to the mass", new[] { "directly proportional to the mass and inversely proportional to the net force", "equal to the net force" }, " of the object."),
            T(Groups[0], "Newton's laws", "Newton's third law", 0, "When body A exerts a force on body B, body B exerts a force of ", "equal magnitude", new[] { "greater magnitude", "smaller magnitude" }, " ", "in the opposite direction on body A", new[] { "in the same direction on body A", "in the opposite direction on body B" }),
            T(Groups[0], "Newton's laws", "Newton's law of universal gravitation", 0, "Every particle with mass attracts every other particle with a force that is ", "directly proportional to the product of their masses", new[] { "directly proportional to the sum of their masses", "inversely proportional to the product of their masses" }, " and ", "inversely proportional to the square of the distance between their centres", new[] { "inversely proportional to the distance between their centres", "directly proportional to the square of the distance between their centres" }),
            T(Groups[0], "Newton's laws", "Frictional force", 1, "The force that ", "opposes the motion", new[] { "causes the motion", "balances the weight" }, " of an object and acts ", "parallel to the surface", new[] { "perpendicular to the surface", "vertically upwards" }, " it is in contact with."),
            T(Groups[0], "Newton's laws", "Static frictional force", 1, "The force that ", "opposes the tendency of motion", new[] { "opposes the motion", "starts the motion" }, " of ", "a stationary object", new[] { "a moving object", "a falling object" }, " relative to a surface."),
            T(Groups[0], "Newton's laws", "Kinetic frictional force", 0, "The force that ", "opposes the motion", new[] { "opposes the tendency of motion", "causes the motion" }, " of ", "a moving object", new[] { "a stationary object", "a falling object" }, " relative to a surface."),
            T(Groups[0], "Vertical projectile motion", "Free fall", 5, "Motion during which ", "the only force", new[] { "the net force", "the largest force" }, " acting on the object is ", "the gravitational force", new[] { "air resistance", "the normal force" }),
            T(Groups[0], "Vertical projectile motion", "Projectile", 2, "An object on which ", "the only force", new[] { "the largest force", "a constant force" }, " acting is ", "the force of gravity", new[] { "the applied force", "the normal force" }),
            T(Groups[1], "Momentum and impulse", "Momentum", 0, "The product of the ", "mass", new[] { "weight", "acceleration" }, " and the ", "velocity", new[] { "speed", "acceleration" }, " of an object."),
            T(Groups[1], "Momentum and impulse", "Principle of conservation of linear momentum", 6, "The ", "total linear momentum", new[] { "total kinetic energy", "velocity of each object" }, " of ", "an isolated system", new[] { "any system", "a system with friction" }, " remains constant (is conserved)."),
            T(Groups[1], "Momentum and impulse", "Impulse", 1, "The product of the ", "net force", new[] { "mass", "momentum" }, " acting on an object and the ", "time", new[] { "distance", "velocity" }, " for which it acts."),
            T(Groups[1], "Work, energy and power", "Work done on an object", 1, "The product of the ", "force", new[] { "power", "mass" }, " and the ", "displacement in the direction of the force", new[] { "distance in any direction", "time the force acts" }),
            T(Groups[1], "Work, energy and power", "Work-energy theorem", 3, "The work done by ", "a net force", new[] { "the gravitational force", "friction" }, " on an object is equal to the ", "change in the kinetic energy", new[] { "change in the potential energy", "total mechanical energy" }, " of the object."),
            T(Groups[1], "Work, energy and power", "Principle of conservation of mechanical energy", 2, "The ", "total mechanical energy", new[] { "kinetic energy", "total momentum" }, " in ", "an isolated system", new[] { "any system", "a system with friction" }, " remains constant."),
            T(Groups[1], "Work, energy and power", "Conservative force", 0, "A force for which the ", "work done", new[] { "time taken", "speed gained" }, " in moving an object between two points is ", "independent of the path taken", new[] { "greater on a longer path", "zero on every path" }),
            T(Groups[1], "Work, energy and power", "Non-conservative force", 3, "A force for which the ", "work done", new[] { "time taken", "speed gained" }, " in moving an object between two points ", "depends on the path taken", new[] { "is independent of the path taken", "is always zero" }),
            T(Groups[1], "Work, energy and power", "Power", 1, "The ", "rate", new[] { "total amount", "force" }, " at which ", "work is done or energy is transferred", new[] { "momentum changes", "charge flows" }),
            T(Groups[2], "Doppler effect", "Doppler effect", 7, "The ", "change in frequency (or pitch)", new[] { "change in speed", "change in loudness" }, " of the sound detected by a listener, because the sound source and the listener ", "have different velocities relative to the medium", new[] { "are a long way apart", "are both at rest" }),
            T(Groups[2], "Photoelectric effect", "Photoelectric effect", 2, "The process in which ", "electrons are ejected from a metal surface", new[] { "protons are ejected from a metal surface", "light is reflected from a metal surface" }, " when light of ", "suitable frequency", new[] { "high intensity", "any colour" }, " shines on it."),
            T(Groups[2], "Photoelectric effect", "Work function", 5, "The ", "minimum energy", new[] { "maximum energy", "kinetic energy" }, " that an electron in a metal needs to ", "be emitted from the metal surface", new[] { "move to a higher energy level", "stay in the metal" }),
            T(Groups[2], "Photoelectric effect", "Threshold frequency", 0, "The ", "minimum frequency", new[] { "maximum frequency", "minimum intensity" }, " of incident light at which ", "electrons are emitted from a particular metal", new[] { "a metal starts to glow", "light is absorbed by any metal" }),
            T(Groups[3], "Electrostatics", "Coulomb's law", 6, "The magnitude of the electrostatic force that one point charge exerts on another is ", "directly proportional to the product of the magnitudes of the charges", new[] { "directly proportional to the sum of the charges", "inversely proportional to the product of the charges" }, " and ", "inversely proportional to the square of the distance between them", new[] { "inversely proportional to the distance between them", "directly proportional to the square of the distance between them" }),
            T(Groups[3], "Electrostatics", "Electric field at a point", 4, "The ", "electrostatic force", new[] { "potential energy", "work done" }, " experienced ", "per unit positive charge", new[] { "per unit negative charge", "per unit mass" }, " placed at that point."),
            T(Groups[3], "Electric circuits", "Ohm's law", 3, "The potential difference across a conductor is ", "directly proportional to the current", new[] { "inversely proportional to the current", "equal to the resistance" }, " in the conductor ", "at constant temperature", new[] { "at constant current", "at any temperature" }),
            T(Groups[3], "Electric circuits", "Emf", 2, "The ", "maximum energy provided (work done)", new[] { "minimum energy lost", "current supplied" }, " by a battery ", "per coulomb (unit charge)", new[] { "per second", "per ohm" }, " passing through it."),
            T(Groups[3], "Electric circuits", "Internal resistance", 0, "The ", "resistance within a battery", new[] { "resistance of the external circuit", "resistance of the connecting wires" }, " that ", "causes energy to be lost (lost volts)", new[] { "stores energy", "increases the emf" }),
            T(Groups[3], "Electrodynamics", "rms current", 3, "The ", "alternating current", new[] { "direct current", "maximum current" }, " that dissipates ", "the same amount of energy (power) as an equivalent direct current", new[] { "the same peak value as a direct current", "half the energy of a direct current" }),
            T(Groups[3], "Electrodynamics", "rms potential difference", 2, "The ", "alternating potential difference", new[] { "direct potential difference", "maximum potential difference" }, " that dissipates ", "the same amount of energy (power) as an equivalent direct potential difference", new[] { "the same peak value as a direct potential difference", "half the energy of a direct potential difference" }),
            T(Groups[3], "Electrodynamics", "Faraday's law (principle of the generator)", 1, "The ", "induced emf", new[] { "magnetic flux", "resistance of the coil" }, " is directly proportional to the ", "rate of change of magnetic flux (flux linkage)", new[] { "magnetic flux", "size of the current" })
        };
        /// <summary>The 23 that the papers asked from June 2023 to November 2026, most often first.</summary>
        public static Term[] Asked => All.Where(t => t.Asked > 0).OrderByDescending(t => t.Asked).ToArray();

        LabChoice group; readonly LabChoice[] terms = new LabChoice[4]; bool hidden; int tested;
        Sign title, words, keys, count; Shape panel, line1;
        public Term Now => All.Where(t => t.Group == Groups[group.Index]).ElementAt(terms[group.Index].Index);
        public bool Hidden => hidden;

        public override string Id => "paper1-definitions";
        public override string Title => "Laws and definitions drill: Paper 1";
        public override string Topic => "Laws and definitions (Paper 1)";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Learn the laws and definitions of Paper 1 with the key words that earn the marks, and test yourself on the 23 that the papers asked from 2023 to 2026.";
        public override string[] Method => new[]
        {
            "Choose a group and a law or term. Read it; the key words are in orange.",
            "Press Hide the key words, say it aloud or write it, then press Show to check.",
            "Press Test me for a random one, and answer the questions: each one was asked in a past paper, the most asked first."
        };
        public override string Model => "These statements are written in our own words, with the key words that the examination guidelines expect. Other words around the same key words also earn the marks.";

        protected override void Build()
        {
            Scene.Look(0, 2.6, 0, 10.5, 0, 4);
            panel = Scene.Shape("F8FAFC", 1, true).Panel(6.6, 3.0); panel.At = new V3(0, 3.0, 0.95);
            line1 = Scene.Shape("F59E0B", 1, true).Panel(6.0, 0.03); line1.At = new V3(0, 3.92, 0.93);
            title = Scene.Label("", 0, 4.2, 0.9, 0.26, "0F172A"); title.Pixels = 17;
            words = Scene.Label("", 0, 2.95, 0.9, 0.22, "1E293B"); words.Pixels = 14;
            keys = Scene.Label("", 0, 1.9, 0.9, 0.16, "B45309"); keys.Pixels = 12;
            count = Scene.Label("", 0, 3.73, 0.9, 0.13, "475569"); count.Pixels = 11;

            group = Choice("group", "Group", Groups, () => { hidden = false; Show(); });
            for (int g = 0; g < Groups.Length; g++) { int k = g; terms[g] = Choice("term" + g, "Law or term", All.Where(t => t.Group == Groups[k]).Select(t => t.Name).ToArray(), () => { hidden = false; Show(); }); terms[g].Visible = () => group.Index == k; }
            var hide = Button("hide", "Hide the key words", () => { hidden = !hidden; Show(); }, true); hide.Text = () => hidden ? "Show the key words" : "Hide the key words";
            Button("test", "Test me", TestMe);
            Read("Topic", () => Now.From);
            Read("Asked in the papers", () => Now.Asked == 0 ? "not from 2023 to 2026" : $"{Now.Asked} of {Sittings} sittings");
            Read("Tested", () => tested.ToString());
            Show();
            Ask();
        }

        void TestMe()
        {
            var pool = Asked; var t = pool[Random.Next(pool.Length)];
            if (t == Now && pool.Length > 1) t = pool.First(x => x != Now);
            Put(t); hidden = true; tested++; Show();
            Message = $"{(t.IsLaw ? "State" : "Define")}: {t.Name}. Say or write it, then press Show the key words.";
        }

        void Put(Term t) { group.Index = Array.IndexOf(Groups, t.Group); terms[group.Index].Index = All.Where(x => x.Group == t.Group).ToList().IndexOf(t); }

        void Show()
        {
            var t = Now; title.Text = t.Name;
            words.Text = Wrap(hidden ? t.Hidden : t.Text, 48);
            keys.Text = hidden ? "Key words hidden" : Wrap($"Key words: {t.Key1} … {t.Key2}", 64);
            count.Text = t.Asked == 0 ? $"{t.From}: in the guidelines; not asked from 2023 to 2026" : $"{t.From}: asked in {t.Asked} of {Sittings} sittings, 2023 to 2026";
            if (!hidden) Message = $"{t.Name}: {t.Text}";
        }

        static string Wrap(string s, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in s.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            lines.Add(line); return string.Join("\n", lines);
        }

        protected override void Tick(double dt) { }

        void Ask()
        {
            foreach (var t in Asked)
            {
                var term = t;
                Questions.Add(new Question
                {
                    Concept = (t.IsLaw ? "State: " : "Define: ") + t.Name, Marks = 2, KeepOrder = true, Show = () => { Put(term); hidden = true; Show(); },
                    Ask = $"{(t.IsLaw ? "State" : "Define")} {Phrase(t)} in words. Fill the gaps with the key words.",
                    Gaps = new Gaps
                    {
                        Heads = new[] { t.IsLaw ? "Law" : "Term", "Statement" },
                        Rows = new[] { $"{t.Name} | {t.Before}[0]{t.Middle}[1]{t.After}" },
                        All = new[] { new Gap(new[] { t.Key1 }.Concat(t.Wrong1).ToArray()) { Help = Hint(t, 1) }, new Gap(new[] { t.Key2 }.Concat(t.Wrong2).ToArray()) { Help = Hint(t, 2) } }
                    },
                    Why = $"{t.Name}: {t.Text}"
                });
            }
            Questions.Add(new Question
            {
                Concept = "An isolated system", Marks = 2, Show = () => { Put(All.First(x => x.Name.StartsWith("Principle of conservation of linear"))); hidden = false; Show(); },
                Ask = "Both conservation laws hold only in an isolated system. What is an isolated system?",
                Options = new[] { "A system on which the net external force is zero", "A system in which nothing moves", "A system with no friction between its parts" }, Right = 0,
                Why = "An isolated system is one on which the resultant external force is zero. Forces between its own parts, like the push in a collision, are allowed.",
                Slips = { new Slip { Option = 2, Code = "isolated-means-frictionless", Help = "Friction inside the system is allowed for momentum: the bodies push and rub on each other. What matters is that no net force acts from outside." } }
            });
            Questions.Add(new Question
            {
                Concept = "Free fall and a projectile", Marks = 2, Show = () => { Put(All.First(x => x.Name == "Free fall")); hidden = false; Show(); },
                Ask = "A ball is thrown upwards. Ignore air resistance. When is it in free fall?",
                Options = new[] { "From the moment it leaves the hand until it lands", "Only on the way down", "Only at the highest point" }, Right = 0,
                Why = "Once it leaves the hand, the only force on the ball is its weight, on the way up, at the top and on the way down. That is free fall.",
                Slips = { new Slip { Option = 1, Code = "free-fall-only-down", Help = "Free fall is about the force, not the direction: going up, the only force on the ball is still its weight." } }
            });
        }

        static readonly string[] WithThe = { "Doppler effect", "Photoelectric effect", "Work-energy theorem", "Work function", "Threshold frequency", "rms current", "rms potential difference", "Work done on an object", "Electric field at a point" };
        static readonly string[] Bare = { "Momentum", "Power", "Emf", "Impulse", "Free fall", "Internal resistance" };
        /// <summary>The term as it stands in a sentence: "Newton's second law", "the work function", "a projectile", "emf".</summary>
        public static string Phrase(Term t)
        {
            string n = t.Name, low = n.Substring(0, 1).ToLowerInvariant() + n.Substring(1);
            if (n.StartsWith("Newton") || n.StartsWith("Coulomb") || n.StartsWith("Ohm") || n.StartsWith("Faraday")) return n;
            if (n.StartsWith("Principle") || WithThe.Contains(n)) return "the " + (n.StartsWith("Doppler") ? n : low);
            if (Bare.Contains(n)) return low;
            return ("aeiou".IndexOf(low[0]) >= 0 ? "an " : "a ") + low;
        }

        static string Hint(Term t, int gap)
        {
            if (t.Key1.Contains("proportional") || t.Key2.Contains("proportional")) return "Say what it is proportional to, and whether directly or inversely. For a force between two bodies, it is the product, and the square of the distance.";
            if (t.Key2 == "an isolated system") return "Conservation laws need an isolated system: no net force from outside.";
            if (t.Name.Contains("fall") || t.Name == "Projectile") return "Only one force acts: the weight. Air resistance is ignored.";
            if (t.Name.Contains("friction")) return "Friction acts along the surface and against the motion, or against the tendency to move when the object is still.";
            if (t.Name.Contains("Work function") || t.Name.Contains("Threshold")) return "It is the least that is needed, for one particular metal.";
            if (t.Name.StartsWith("rms")) return "rms compares an AC with the DC that gives the same heating.";
            if (t.Name == "Doppler effect") return "The frequency the listener hears changes because the source and the listener move relative to the air.";
            return "Look at the board: the key words are in orange.";
        }
    }
}
