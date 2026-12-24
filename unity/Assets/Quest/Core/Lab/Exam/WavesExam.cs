using System;

namespace Quest.Lab
{
    public static class WavesExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new SirenDrivesPast(), () => new DriveTowardsSiren(), () => new TrainHooterEcho(), () => new StarSpectraShift(),
            () => new PhotocellThreeColours(), () => new PhotonEnergyGraph(), () => new ElectroscopeUltraviolet(), () => new EnergyLevelSpectra()
        };
    }
}
