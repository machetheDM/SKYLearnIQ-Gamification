using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Analytical, from the easiest to the hardest.</summary>
    static class AnalyticalMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new TriangleFarm(), () => new ParallelogramRoof(), () => new NoFlyZone(), () => new MastAndRoad(), () => new ClothPattern(), () => new PipeAndBeam(), () => new BuildersSquare(), () => new TwoSpotlights(), () => new KiteGarden(), () => new BaleInSunlight(), () => new MineDrill()
        };
    }
}
