using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Finance, in the order in which a learner should meet them.</summary>
    static class FinanceMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new SimpleOrCompound(), () => new TaxiLosesValue(), () => new EffectiveRate(), () => new MoneyTimeline(), () => new SavingsJar(), () => new HouseLoan(), () => new PaymentDates(), () => new LoanOffers(), () => new PyramidScheme(),
        };
    }
}
