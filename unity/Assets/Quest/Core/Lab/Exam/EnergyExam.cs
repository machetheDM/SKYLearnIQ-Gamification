using System;

namespace Quest.Lab
{
    public static class EnergyExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new EnergyChuteProblem(),
            () => new EnergyRopeBreaks(),
            () => new EnergyFloorPull(),
            () => new EnergyRampDown(),
            () => new EnergyUnknownMass(),
            () => new EnergyBorehole(),
            () => new EnergyWreckingBall(),
            () => new EnergyCarpetTest(),
        };
    }
}
