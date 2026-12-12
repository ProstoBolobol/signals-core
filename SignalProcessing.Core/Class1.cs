
using System;

namespace SignalProcessing.Core
{
    public class SingleChannelSignal
    {
        public float[] Data { get; }

        public float Frequency { get; }

        public float[] TimeTicks
        {
            get
            {
                float[] timeTicks = new float[Data.Length];

                for (int i = 0; i < Data.Length; i++)
                    timeTicks[i] = (float)i / Frequency;

                return timeTicks;
            }
        }

        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (frequency <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(frequency),
                    "Частота должна быть положительной");

            Data = data;
            Frequency = frequency;
        }
    }
}
