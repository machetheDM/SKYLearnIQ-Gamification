using System;

namespace Quest.Lab
{
    public static class OrganicLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new MoleculeBuilder(), () => new OrganicPassports(), () => new OrganicDraw(), () => new OrganicMoves(), () => new OrganicDetective(), () => new OrganicEquations(), () => new OrganicFourSteps(), () => new EsterPreparation(), () => new AlkaneAlkeneBromine(), () => new BoilingPoints(), () => new RecreateVapourGraph(),
            () => new SlimeCrossLinks(), () => new CrackingAlkanes(), () => new FuelSafety()
        };
    }
}
