using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Algebra, from the easiest to the hardest.</summary>
    static class AlgebraMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new GardenPath(),
            () => new TwoPumps(),
            () => new SafeDepth(),
            () => new HiddenQuadratic(),
            () => new LadderSurd(),
            () => new TwoKraals(),
            () => new SpiralTiles(),
            () => new DroneNet(),
            () => new NumberRoom(),
        };
    }
}
