using System;

namespace Quest.Lab
{
    /// <summary>The activities of MathsTopic.Functions, in the order in which a learner should meet them.</summary>
    static class FunctionsMaths
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new WaterJetParabola(), () => new HyperbolaShare(), () => new ExponentialPond(), () => new GraphShifter(),
            () => new FunctionScanner(), () => new MirrorInverse(), () => new LogLadder(), () => new CompareGraphs(), () => new AverageGradientRoad()
        };
    }
}
