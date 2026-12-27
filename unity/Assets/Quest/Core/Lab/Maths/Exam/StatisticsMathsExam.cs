using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Statistics, from the easiest to the hardest.</summary>
    static class StatisticsMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new CandleLine(),
            () => new SpekboomHeights(),
            () => new LongJumpBoxes(),
            () => new AvocadoOgive(),
            () => new FlatsHistogram(),
            () => new MelonScatter(),
            () => new RainPages(),
        };
    }
}
