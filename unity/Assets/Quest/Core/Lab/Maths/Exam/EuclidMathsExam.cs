using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Euclid, from the easiest to the hardest.</summary>
    static class EuclidMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new PipeUnderRoad(),
            () => new LibraryWindow(),
            () => new StationClock(),
            () => new SchoolMosaic(),
            () => new SalonMirror(),
            () => new StringArt(),
            () => new SailAndFlag(),
            () => new VineyardBlocks(),
            () => new FarmGate(),
            () => new BirdDam(),
            () => new RoundLodge(),
            () => new WireRing(),
            () => new BeadHanging(),
        };
    }
}
