
using System;

namespace SignalProcessing.Core
{
    public class SingleChannelSignal
    {
        public double Frequency { get; }

        public double[] Signal { get; }

        public double[] TimeTicks
        {
            get
            {
                double[] timeTicks = new double[Signal.Length];

                for (int i = 0; i < timeTicks.Length; i++)
                {
                    timeTicks[i] = i / Frequency;
                }

                return timeTicks;
            }
        }

        public SingleChannelSignal(double frequency, double[] signal)
        {
            Frequency = frequency;
            Signal = signal;
        }
    }
}
