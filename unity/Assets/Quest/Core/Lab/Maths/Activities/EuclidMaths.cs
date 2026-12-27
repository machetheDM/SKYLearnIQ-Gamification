using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Euclid, in the order in which a learner should meet them.</summary>
    static class EuclidMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new KiteSticks(),
            () => new ChordAndCentre(),
            () => new AngleAtCentre(),
            () => new CyclicQuadHinges(),
            () => new TangentChordSwing(),
            () => new ParallelLineRatio(),
            () => new SimilarShadows(),
            () => new PythagorasSimilar(),
        };
    }
}
