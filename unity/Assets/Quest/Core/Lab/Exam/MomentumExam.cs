using System;

namespace Quest.Lab
{
    public static class MomentumExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new MomentumSpringRamp(), () => new MomentumStickBall(), () => new MomentumBulletBlock(), () => new MomentumBumperCars(), () => new MomentumSkateThrow(), () => new MomentumCocopans(), () => new MomentumBallVectors(), () => new MomentumAirBag()
        };
    }
}
