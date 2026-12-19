using System;

namespace SignalProcessing.Core
{
    public static class SignalGeneratorFactory
    {
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            if (parameters is SineParameters sine)
                return new SineGenerator(
                    sine.Period,
                    sine.Phase,
                    sine.Amplitude);

            if (parameters is LineParameters line)
                return new LineGenerator(
                    line.K,
                    line.B);

            if (parameters is NoiseParameters noise)
                return new NoiseGenerator(noise.Range);

            throw new NotSupportedException(
                "Неподдерживаемый тип параметров: " +
                parameters.GetType().Name);
        }
    }
}