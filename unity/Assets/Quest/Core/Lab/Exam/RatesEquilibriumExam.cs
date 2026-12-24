using System;

namespace Quest.Lab
{
    public static class RatesEquilibriumExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new RatesMassLoss(),
            () => new RatesGasSyringe(),
            () => new RatesEnergyPass(),
            () => new RatesSealedGas(),
            () => new EquilibriumThreeChanges(),
            () => new EquilibriumTwoRates(),
            () => new EquilibriumCarbonFurnace(),
            () => new EquilibriumAmmoniaYield(),
        };
    }
}
