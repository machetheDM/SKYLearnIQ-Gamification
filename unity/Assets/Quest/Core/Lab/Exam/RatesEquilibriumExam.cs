using System;

namespace Quest.Lab
{
    public static class RatesEquilibriumExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new RatesMassLoss(),
            () => new RatesGasSyringe(),
        };
    }
}
