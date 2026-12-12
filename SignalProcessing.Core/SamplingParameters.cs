using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры дискретизации сигнала.
    /// </summary>
    public sealed class SamplingParameters
    {
        public float SamplingRate { get; }
        public float Duration { get; }

        public int SampleCount
        {
            get { return (int)(SamplingRate * Duration); }
        }

        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(samplingRate));

            if (duration <= 0)
                throw new ArgumentOutOfRangeException(nameof(duration));

            SamplingRate = samplingRate;
            Duration = duration;
        }

        public float TimeAt(int index)
        {
            return index / SamplingRate;
        }
    }
}
