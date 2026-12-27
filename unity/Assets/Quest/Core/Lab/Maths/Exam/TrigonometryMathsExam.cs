using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Trigonometry, from the easiest to the hardest.</summary>
    static class TrigonometryMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new CraneTerminalArm(), () => new TurbineReduction(), () => new FireLadder(), () => new LighthouseIdentity(), () => new BeltWheels(), () => new PlanetariumStar(), () => new PaperFan(), () => new LaserShow(), () => new SewingMachine(), () => new PaintedGable(), () => new RobotAndBeacon(), () => new ShadeMast(), () => new ScreenInThePark(), () => new MovingBalls()
        };
    }
}
