using System;

namespace Quest.Lab
{
    /// <summary>The exam problems of MathsTopic.Patterns, from the easiest to the hardest.</summary>
    static class PatternsMathsExam
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            () => new BlockRace(),
            () => new MosaicPanels(),
            () => new DiverDepth(),
            () => new SigmaShelves(),
            () => new IlalaBasket(),
            () => new WaterChain(),
            () => new WaterholeCamera(),
            () => new EndlessTower(),
            () => new SoundGarden(),
        };
    }
}
