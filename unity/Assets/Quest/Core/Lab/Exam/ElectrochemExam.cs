using System;

namespace Quest.Lab
{
    public static class ElectrochemExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new ChlorineCell(), () => new HydrogenCell(), () => new EmfConcentration(), () => new MetalsInSolutions(),
            () => new ElectroplatedCup(), () => new ImpureCopper(), () => new BrineInTubes(), () => new CopperOnCarbon()
        };
    }
}
