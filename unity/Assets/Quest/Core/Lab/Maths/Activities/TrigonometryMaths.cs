using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Trigonometry, in the order in which a learner should meet them.</summary>
    static class TrigonometryMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new BigWheelRatios(), () => new ReductionMirrors(), () => new CompoundLadder(), () => new IdentityBalance(), () => new CoilSolutions(), () => new WavePrinter(), () => new TriangleCamp(), () => new TowerTwoObservers(), () => new TwelveMatches(),
        };
    }
}
