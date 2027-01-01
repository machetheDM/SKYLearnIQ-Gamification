using System;

namespace Quest.Lab
{
    public static class RatesEquilibriumLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ThiosulphateRate(), () => new GasSyringeRate(), () => new RateChain(), () => new RecreateRateGraph(), () => new RecreateEnergyGraph(), () => new RecreateMaxwellGraph(), () => new PeroxideCatalyst(), () => new CollisionTheory(),
            () => new CobaltEquilibrium(), () => new No2Equilibrium(), () => new ChromateEquilibrium(), () => new KcSimulation(), () => new KcTrainer(), () => new ExplainRatesEquilibrium(), () => new RecreateEquilibriumGraph(), () => new HaberProcess()
        };
    }
}
