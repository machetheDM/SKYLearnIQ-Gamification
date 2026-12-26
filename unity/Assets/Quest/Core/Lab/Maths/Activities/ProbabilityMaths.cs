using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Probability, in the order in which a learner should meet them.</summary>
    static class ProbabilityMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new VennField(),
            () => new TreeRoads(),
            () => new TwoWayTable(),
            () => new ManyTries(),
            () => new NumberPlates(),
            () => new SeatsInARow(),
        };
    }
}
