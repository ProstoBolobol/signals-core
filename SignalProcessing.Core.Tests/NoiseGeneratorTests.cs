using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class NoiseGeneratorTests
    {
        [Fact]
        public void Test55()
        {
            // Проверяет диапазон шума и повторяемость результата с фиксированным seed.
            // Arrange
            float range = 5;

            SamplingParameters sampling =
                new SamplingParameters(100, 1);

            NoiseGenerator generator1 =
                new NoiseGenerator(range, () => new Random(42));

            NoiseGenerator generator2 =
                new NoiseGenerator(range, () => new Random(42));

            // Act
            SingleChannelSignal signal1 =
                generator1.Generate(sampling);

            SingleChannelSignal signal2 =
                generator2.Generate(sampling);

            // Assert
            foreach (float value in signal1.Data)
            {
                Assert.InRange(value, -range, range);
            }

            Assert.Equal(signal1.Data, signal2.Data);
        }
    }
}