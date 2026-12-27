using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Statistics, in the order in which a learner should meet them.</summary>
    static class StatisticsMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new MoveTheMean(),
            () => new BoxAndWhisker(),
            () => new HistogramToOgive(),
            () => new RegressionLine(),
            () => new PredictOrNot(),
        };
    }
}
