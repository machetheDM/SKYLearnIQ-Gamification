using System;

namespace Quest.Lab
{
    /// <summary>Energy of reactions, the kind of reactant, the size of Kc. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpChangeLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new EnergyProfile(), () => new RateMetals(), () => new KcSize()
        };
    }
}
