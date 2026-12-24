using System;

namespace Quest.Lab
{
    public static class NewtonExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new NewtonTablePulley(),
            () => new NewtonSlipGraph(),
            () => new NewtonSlopingString(),
            () => new NewtonRampPair(),
            () => new NewtonSteadySlope(),
            () => new NewtonAngledPull(),
            () => new NewtonGravitation(),
            () => new NewtonCeilingPulley(),
        };
    }
}
