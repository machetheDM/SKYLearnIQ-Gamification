using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the matter experiments share: atoms, writing on a board, and short ways to add questions.</summary>
    public abstract class AtpMatterExperiment : Experiment
    {
        public override string Subject => "Chemistry";

        /// <summary>A question with one right option, which is written first. A wrong option may have an empty code.</summary>
        protected Question Pick(string concept, int marks, string ask, string why, string right, params (string text, string code, string help)[] wrong)
        {
            var q = new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Options = new[] { right }.Concat(wrong.Select(w => w.text)).ToArray(), Right = 0 };
            for (int i = 0; i < wrong.Length; i++) if (wrong[i].code != "") q.Slips.Add(new Slip { Option = i + 1, Code = wrong[i].code, Help = wrong[i].help });
            Questions.Add(q); return q;
        }

        /// <summary>A question with a number as its answer.</summary>
        protected Question Work(string concept, int marks, string unit, string ask, Func<double> answer, Func<string[]> working, params (string code, Func<double> value, string help)[] slips)
        {
            var q = new Question { Concept = concept, Marks = marks, Unit = unit, Ask = ask, Answer = answer, Working = working, Within = 0.02 };
            foreach (var (code, value, help) in slips) q.Slips.Add(new Slip { Code = code, Value = value, Help = help });
            Questions.Add(q); return q;
        }

        /// <summary>Text painted on a prop, in the prop's own space.</summary>
        protected Sign Write(Prop on, string text, double x, double y, double z, double size, string colour = "0F172A")
        { var s = new Sign { Id = "w" + (Scene.Signs.Count + 1), Parent = on, Text = text, At = new V3(x, y, z), Size = size, Colour = colour }; Scene.Signs.Add(s); return s; }

        protected static double Clamp(double v, double low = 0, double high = 1) => Math.Min(high, Math.Max(low, v));
        protected static double Smooth(double t) { t = Clamp(t); return t * t * (3 - 2 * t); }
    }

    /// <summary>Atoms as balls, for pictures of substances. Radii are in the picture's own units, where a unit is about one bond.</summary>
    static class AtpMatterAtoms
    {
        public class Look { public string Colour; public double Radius, Mass; }
        /// <summary>Relative atomic masses as on the NSC periodic table.</summary>
        public static readonly Dictionary<string, Look> Of = new Dictionary<string, Look>
        {
            ["H"] = new Look { Colour = "F8FAFC", Radius = 0.62, Mass = 1 }, ["C"] = new Look { Colour = "2B2F36", Radius = 0.8, Mass = 12 }, ["N"] = new Look { Colour = "2563EB", Radius = 0.78, Mass = 14 },
            ["O"] = new Look { Colour = "DC2626", Radius = 0.78, Mass = 16 }, ["F"] = new Look { Colour = "65A30D", Radius = 0.76, Mass = 19 }, ["Na"] = new Look { Colour = "7C3AED", Radius = 0.92, Mass = 23 },
            ["S"] = new Look { Colour = "FACC15", Radius = 0.92, Mass = 32 }, ["Cl"] = new Look { Colour = "16A34A", Radius = 0.95, Mass = 35.5 }, ["Ca"] = new Look { Colour = "F59E0B", Radius = 1.05, Mass = 40 },
            ["Cu"] = new Look { Colour = "B45309", Radius = 1, Mass = 63.5 }
        };
        /// <summary>A number that looks random from 0 to 1, but is always the same for the same i and k.</summary>
        public static double Any(int i, int k) { double x = Math.Sin(i * 12.9898 + k * 78.233 + 1.7) * 43758.5453; return x - Math.Floor(x); }
        /// <summary>Goes from 0 to 1 and back again, for a molecule that flies between two walls.</summary>
        public static double Bounce(double t) { t -= Math.Floor(t); return t < 0.5 ? 2 * t : 2 - 2 * t; }
    }

    /// <summary>One formula of a balanced equation, with the places of its atoms in a picture.</summary>
    class AtpMatterFormula
    {
        public readonly string Text; public readonly bool Left; public readonly (string el, double x, double y)[] Atoms;
        public AtpMatterFormula(string text, bool left, params (string, double, double)[] atoms) { Text = text; Left = left; Atoms = atoms; }
        public int Count(string el) => Atoms.Count(a => a.el == el);
        public double Mass => Atoms.Sum(a => AtpMatterAtoms.Of[a.el].Mass);
        /// <summary>The elements in the order of the formula, such as Ca, C, O.</summary>
        public string[] Elements => Atoms.Select(a => a.el).Distinct().ToArray();
    }
}
