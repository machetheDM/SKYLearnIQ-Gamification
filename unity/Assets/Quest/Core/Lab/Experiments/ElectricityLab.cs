using System;

namespace Quest.Lab
{
    public static class ElectricityLab
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new InternalResistance(), () => new RecreateCircuitGraph(), () => new SeriesParallel(), () => new LostVolts(), () => new OhmicLamp(), () => new Induction(), () => new DcMotor(), () => new Generator(), () => new RecreateGeneratorGraph(), () => new AcRms(), () => new PowerLines()
        };
    }
}
