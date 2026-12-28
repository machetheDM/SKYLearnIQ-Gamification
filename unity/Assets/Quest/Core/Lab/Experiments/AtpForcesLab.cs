using System;

namespace Quest.Lab
{
    /// <summary>Forces, momentum: lifts, friction, seat belts, change in momentum. These fill gaps between the lab and the ATP: see docs/atp-coverage.md.</summary>
    public static class AtpForcesLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new NewtonLift(), () => new NewtonFriction(), () => new RecreateFrictionGraph(), () => new NewtonSeatBelt(), () => new MomentumChange(), () => new RecreateMomentumGraph()
        };
    }
}
