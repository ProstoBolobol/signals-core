using System;

namespace SignalProcessing.Core
{
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float range;
        private readonly Func<Random> randomFactory;

        public NoiseGenerator(float range, Func<Random> randomFactory = null)
        {
            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range));

            this.range = range;
            this.randomFactory = randomFactory ?? (() => new Random());
        }

        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            Random random = randomFactory();
            double[] data = new double[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (random.NextDouble() * 2 - 1) * range;
            }

            return new SingleChannelSignal(sampling.SamplingRate, data);
        }
    }
}