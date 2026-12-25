using System;

namespace Quest.Lab
{
    /// <summary>pH scale, neutralisation, oxidation numbers, a cell that goes flat. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpIonsLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new PhScale(), () => new NeutralisationPairs(), () => new OxidationNumbers(), () => new CellGoesFlat(),
        };
    }
}
