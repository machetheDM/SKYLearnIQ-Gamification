using System;

namespace Quest.Lab
{
    /// <summary>Reactions with their conditions, aldehydes and ketones, naming. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpOrganicLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ReactionMap(), () => new NameTheMolecule(), () => new CarbonylCompounds()
        };
    }
}
