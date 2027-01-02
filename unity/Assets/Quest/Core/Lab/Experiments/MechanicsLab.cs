using System;

namespace Quest.Lab
{
    public static class MechanicsLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new Paper1Definitions(), () => new MomentumTrolleys(), () => new MomentumBeforeAfter(), () => new NewtonsCradle(), () => new FreeFall(), () => new BallThrownUp(), () => new RecreateProjectileGraph(),
            () => new WorkEnergyIncline(), () => new PowerStairs(), () => new EscapeRoad()
        };
    }
}
