using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Functions, from the easiest to the hardest.</summary>
    static class FunctionsMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new ZipLineValley(),
            () => new GardenPaths(),
            () => new FarewellCakes(),
            () => new SlideOverArch(),
            () => new BridgeCable(),
            () => new WetlandRoad(),
            () => new TheatreLights(),
            () => new DeltaKite(),
            () => new SteelWave(),
            () => new SoupFreezer(),
            () => new TigerfishDam(),
            () => new SilverLeaf(),
        };
    }
}
