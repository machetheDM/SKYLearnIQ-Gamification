using System;

namespace Quest.Lab
{
    public static class ElectrostaticsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new FieldPatternPair(), () => new ZeroFieldPoint(), () => new HangingBallsShare(), () => new ThreadAngle(), () => new FloatingSphere(), () => new CornerCharges(),
            () => new ThreeInLine(), () => new FieldDistanceGraph(),
        };
    }
}
