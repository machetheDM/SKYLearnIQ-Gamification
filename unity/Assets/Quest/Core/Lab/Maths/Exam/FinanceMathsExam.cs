using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Finance, from the easiest to the hardest.</summary>
    static class FinanceMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new MarimbaPrice(),
            () => new TractorValue(),
            () => new SinkingFund(),
            () => new HomeLoan(),
            () => new TwoBanks(),
            () => new TrailerSavings(),
            () => new StudyMoney(),
            () => new PumpLoan(),
        };
    }
}
