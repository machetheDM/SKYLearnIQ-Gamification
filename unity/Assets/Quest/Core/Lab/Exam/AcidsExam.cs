using System;

namespace Quest.Lab
{
    public static class AcidsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ExamAcidsMixture(), () => new ExamAcidsAntacid()
        };
    }
}
