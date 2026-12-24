using System;

namespace Quest.Lab
{
    public static class ElectrodynamicsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new FivePositions(),
            () => new UnknownPole(),
        };
    }
}
