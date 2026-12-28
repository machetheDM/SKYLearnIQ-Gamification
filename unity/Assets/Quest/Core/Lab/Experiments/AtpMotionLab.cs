using System;

namespace Quest.Lab
{
    /// <summary>Projectile equations, power at constant speed, field lines, machines at work. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpMotionLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ProjectileEquations(), () => new EnergyConstantSpeed(), () => new RecreateSlopeGraph(), () => new FieldLines(), () => new RecreateFieldGraph(), () => new MachinesAtWork(),
        };
    }
}
