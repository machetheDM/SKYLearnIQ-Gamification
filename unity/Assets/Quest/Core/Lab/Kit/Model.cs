using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the lab code knows about one Blender model. Written by blender/build_lab.py.</summary>
    public class Model
    {
        public readonly string Name;
        public readonly string[] Parts;
        public readonly Dictionary<string, V3> Anchors;
        readonly double[] inner;    // inside of a vessel: radius, height, radius, height...

        public Model(string name, string[] parts, Dictionary<string, V3> anchors, double[] inner)
        { Name = name; Parts = parts; Anchors = anchors; this.inner = inner; }

        public bool IsVessel => inner.Length > 0;
        /// <summary>The inside volume in cm³. One cubic unit is 1 000 cm³.</summary>
        public double Capacity => IsVessel ? VolumeTo(inner[inner.Length - 1]) : 0;

        double VolumeTo(double top)
        {
            double v = 0;
            for (int i = 0; i + 3 < inner.Length; i += 2)
            {
                double r0 = inner[i], y0 = inner[i + 1], r1 = inner[i + 2], y1 = inner[i + 3];
                if (top <= y0 || y1 <= y0) continue;
                double y = Math.Min(top, y1), r = r0 + (r1 - r0) * (y - y0) / (y1 - y0);
                v += Math.PI / 3 * (y - y0) * (r0 * r0 + r0 * r + r * r) * 1000;
            }
            return v;
        }

        /// <summary>The height the liquid reaches when the vessel holds this many cm³.</summary>
        public double LevelFor(double volume)
        {
            double low = inner[1], high = inner[inner.Length - 1];
            for (int i = 0; i < 40; i++) { double mid = (low + high) / 2; if (VolumeTo(mid) < volume) low = mid; else high = mid; }
            return (low + high) / 2;
        }

        /// <summary>The liquid's outline up to a height, slightly inside the glass.</summary>
        internal List<(double r, double y)> Outline(double top)
        {
            var o = new List<(double, double)> { (0, inner[1]) };
            for (int i = 0; i < inner.Length; i += 2)
            {
                if (inner[i + 1] >= top)
                {
                    if (i == 0) break;
                    double k = (top - inner[i - 1]) / (inner[i + 1] - inner[i - 1]);
                    o.Add((Math.Max(0, inner[i - 2] + (inner[i] - inner[i - 2]) * k - 0.006), top));
                    break;
                }
                o.Add((Math.Max(0, inner[i] - 0.006), inner[i + 1]));
            }
            o.Add((0, top));
            return o;
        }
    }

    /// <summary>Every model made in Blender.</summary>
    public static class Kit
    {
        static readonly Dictionary<string, Model> all = new[]
        {
            KitCommon.All, KitMechanics.All, KitWaves.All, KitElectricity.All, KitOrganic.All, KitRatesEquilibrium.All, KitAcids.All, KitElectrochem.All,
            KitAtpForces.All, KitAtpMotion.All, KitAtpMatter.All, KitAtpOrganic.All, KitAtpChange.All, KitAtpIons.All,
            KitExamNewton.All, KitExamProjectile.All, KitExamMomentum.All, KitExamEnergy.All, KitExamWaves.All, KitExamElectrostatics.All, KitExamCircuits.All, KitExamElectrodynamics.All, KitExamOrganic.All, KitExamRatesEquilibrium.All, KitExamAcids.All, KitExamElectrochem.All,
            KitMathsAlgebra.All, KitMathsPatterns.All, KitMathsFunctions.All, KitMathsFinance.All, KitMathsCalculus.All, KitMathsProbability.All, KitMathsStatistics.All, KitMathsAnalytical.All, KitMathsTrigonometry.All, KitMathsEuclid.All,
            KitMathsExamAlgebra.All, KitMathsExamPatterns.All, KitMathsExamFunctions.All, KitMathsExamFinance.All, KitMathsExamCalculus.All, KitMathsExamProbability.All, KitMathsExamStatistics.All, KitMathsExamAnalytical.All, KitMathsExamTrigonometry.All, KitMathsExamEuclid.All
        }.SelectMany(x => x).ToDictionary(m => m.Name);

        public static Model Get(string name) => all.TryGetValue(name, out var m) ? m : throw new ArgumentException($"There is no model called {name}. Add it in blender/lab and run build_lab.py.");
        public static IEnumerable<Model> All => all.Values;
    }
}
