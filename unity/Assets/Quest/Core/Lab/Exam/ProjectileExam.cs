using System;

namespace Quest.Lab
{
    public static class ProjectileExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new BalconyBounce(), () => new ProjectileBalloonDrop(), () => new ProjectileBalloonRise(),
            () => new ProjectileTwoFromRoof(), () => new ProjectileTwoMeet(),
            () => new ProjectileGraphBounce(), () => new ProjectileDropPast(), () => new ProjectilePastDoor()
        };
    }
}
