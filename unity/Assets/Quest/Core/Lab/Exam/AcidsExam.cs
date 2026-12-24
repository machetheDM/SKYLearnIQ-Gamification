using System;

namespace Quest.Lab
{
    public static class AcidsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ExamAcidsMixture(), () => new ExamAcidsBarium(), () => new ExamAcidsAntacid(), () => new ExamAcidsLimestone(), () => new ExamAcidsWashingSoda(), () => new ExamAcidsCleaner(),
            () => new ExamAcidsLamps(), () => new ExamAcidsWater()
        };
    }
}
