using System;

namespace Quest.Lab
{
    public static class NewtonExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new NewtonTablePulley(),
        };
    }
}
