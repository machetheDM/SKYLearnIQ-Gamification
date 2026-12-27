using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Probability, from the easiest to the hardest.</summary>
    static class ProbabilityMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new VennTriathlon(),
            () => new LockerCodes(),
            () => new PackhouseCrates(),
            () => new BeadTree(),
            () => new WaterAlarms(),
            () => new WaterholePhotos(),
            () => new RainyTaxi(),
            () => new BoatSeats(),
            () => new FairStand(),
        };
    }
}
