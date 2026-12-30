using System;

namespace Quest.Lab
{
    public static class CircuitsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new CircuitsLampSwitch(), () => new CircuitsFourResistors(), () => new CircuitsCarBattery(), () => new CircuitsRatedBulbs(),
            () => new CircuitsShortCircuit(), () => new CircuitsVoltmeters(), () => new CircuitsSameBulbs(), () => new CircuitsBatteryGraph(), () => new CircuitsChain(),
        };
    }
}
