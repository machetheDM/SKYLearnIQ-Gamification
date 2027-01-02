using System;

namespace Quest.Lab
{
    /// <summary>
    /// The items made for Grade 11 alone (IMathsGrade with Grade 11), in the order of docs/mathematics-grade-11-plan.md. They are not on the Grade 12 shelf,
    /// and the Grade 12 mock papers don't use them.
    /// </summary>
    static class Grade11Maths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new NeonSign(),
            () => new DolphinLine(),
            () => new SchoolMural(),
        };
    }
}
