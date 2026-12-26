using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Analytical, in the order in which a learner should meet them.</summary>
    static class AnalyticalMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new TownMap(), () => new BoomInclination(), () => new TriangleLines(), () => new ShapeProver(), () => new CircleEquation(), () => new TangentCourse(), () => new TwoCircles()
        };
    }
}
