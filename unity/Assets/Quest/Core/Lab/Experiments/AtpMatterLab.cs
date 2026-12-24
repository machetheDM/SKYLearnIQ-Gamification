using System;

namespace Quest.Lab
{
    /// <summary>Mass and moles, gas volume, forces between molecules, melting and boiling. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpMatterLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ConservationOfMass(), () => new MolarGasVolume(), () => new IntermolecularForces(), () => new HeatingCurve()
        };
    }
}
