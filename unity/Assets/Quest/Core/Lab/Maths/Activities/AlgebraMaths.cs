using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Algebra, in the order in which a learner should meet them.</summary>
    static class AlgebraMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new AlgebraTiles(),
            () => new RootsAndWaterLevel(),
            () => new TunnelInequality(),
            () => new PowerBlocks(),
            () => new SurdSquares(),
            () => new SquaringTrap(),
            () => new PathsThatMeet(),
        };
    }
}
