using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Calculus, in the order in which a learner should meet them.</summary>
    static class CalculusMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new SecantToTangent(), () => new GrowingSquare(), () => new HeadlightTangent(), () => new FactorTheoremBox(), () => new CubicCoaster(), () => new ThreeGraphs(), () => new FoldABox(), () => new LeastMetalCan(), () => new FillingCone(),
        };
    }
}
