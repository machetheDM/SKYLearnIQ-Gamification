using System;

namespace Quest.Lab
{
    public static class AcidsLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new OxalicTitration(), () => new BackTitration(), () => new ExcessTrainer(), () => new PhTrainer(), () => new TitrationExtras(), () => new AcidsDefinitions(), () => new AcidsStrength(), () => new AcidsPairs(), () => new IndicatorsKw(), () => new StandardSolution(), () => new VinegarTitration(), () => new IndicatorChoice(), () => new RecreatePhCurve(),
            () => new StrongWeakAcids(), () => new SaltHydrolysis(), () => new MineDrainage()
        };
    }
}
