using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Patterns, in the order in which a learner should meet them.</summary>
    static class PatternsMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new StadiumRows(), () => new TilePattern(), () => new GeometricStrips(), () => new BouncingBallSeries(), () => new SigmaConveyor()
        };
    }
}
