using System;

namespace Quest.Lab
{
    public static class OrganicExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new OrganicTable(), () => new OrganicFlow(), () => new OrganicMajor(), () => new OrganicBranch(), () => new OrganicForces(), () => new OrganicBottles(), () => new OrganicCracking(), () => new OrganicPiston()
        };
    }
}
