using System;

namespace Quest.Lab
{
    public static class AcidsLab
    {
        public static readonly Func<Experiment>[] All = { () => new OxalicTitration() };
    }
}
