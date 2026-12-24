using System;

namespace Quest.Lab
{
    public static class CircuitsExam
    {
        public static readonly Func<Experiment>[] All =
        {
            () => new CircuitsLampSwitch(),
        };
    }
}
